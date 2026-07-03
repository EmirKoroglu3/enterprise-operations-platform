using EOP.BuildingBlocks.Microsoft;
using Microsoft.Graph;
using Microsoft.Graph.Models;

namespace EOP.Infrastructure.Microsoft.Providers;

internal sealed class TeamsProvider : ITeamsProvider
{
    public async Task<TeamsOperationResult> SendChatMessageAsync(
        TeamsChatMessageRequest request, string accessToken, CancellationToken cancellationToken = default)
    {
        var client = MicrosoftGraphProvider.CreateGraphClient(accessToken);
        var body = new ChatMessage
        {
            Body = new ItemBody { Content = request.Content, ContentType = BodyType.Text }
        };
        var message = await client.Chats[request.ChatId].Messages.PostAsync(body, cancellationToken: cancellationToken);
        return new TeamsOperationResult(message?.Id, true);
    }

    public async Task<TeamsOperationResult> SendChannelMessageAsync(
        TeamsChannelMessageRequest request, string accessToken, CancellationToken cancellationToken = default)
    {
        var client = MicrosoftGraphProvider.CreateGraphClient(accessToken);
        var body = new ChatMessage
        {
            Body = new ItemBody { Content = request.Content, ContentType = BodyType.Html }
        };
        var message = await client.Teams[request.TeamId].Channels[request.ChannelId].Messages
            .PostAsync(body, cancellationToken: cancellationToken);
        return new TeamsOperationResult(message?.Id, true);
    }

    public async Task<TeamsOperationResult> CreateTeamAsync(
        TeamsCreateTeamRequest request, string accessToken, CancellationToken cancellationToken = default)
    {
        var client = MicrosoftGraphProvider.CreateGraphClient(accessToken);
        var team = new Team
        {
            DisplayName = request.DisplayName,
            Description = request.Description,
            Members = []
        };
        var created = await client.Teams.PostAsync(new Team { DisplayName = request.DisplayName, Description = request.Description },
            cancellationToken: cancellationToken);
        return new TeamsOperationResult(created?.Id, true);
    }

    public async Task<TeamsOperationResult> CreateChannelAsync(
        TeamsCreateChannelRequest request, string accessToken, CancellationToken cancellationToken = default)
    {
        var client = MicrosoftGraphProvider.CreateGraphClient(accessToken);
        var channel = new Channel { DisplayName = request.DisplayName, Description = request.Description };
        var created = await client.Teams[request.TeamId].Channels.PostAsync(channel, cancellationToken: cancellationToken);
        return new TeamsOperationResult(created?.Id, true);
    }

    public async Task<TeamsOperationResult> AddMembersAsync(
        TeamsMemberRequest request, string accessToken, CancellationToken cancellationToken = default)
    {
        var client = MicrosoftGraphProvider.CreateGraphClient(accessToken);
        foreach (var userId in request.UserIds)
        {
            var body = new AadUserConversationMember
            {
                Roles = ["member"],
                AdditionalData = new Dictionary<string, object> { ["user@odata.bind"] = $"https://graph.microsoft.com/v1.0/users('{userId}')" }
            };
            await client.Teams[request.TeamId].Members.PostAsync(body, cancellationToken: cancellationToken);
        }
        return new TeamsOperationResult(null, true, $"{request.UserIds.Count} member(s) added.");
    }

    public async Task<TeamsOperationResult> RemoveMembersAsync(
        TeamsMemberRequest request, string accessToken, CancellationToken cancellationToken = default)
    {
        var client = MicrosoftGraphProvider.CreateGraphClient(accessToken);
        var members = await client.Teams[request.TeamId].Members.GetAsync(cancellationToken: cancellationToken);
        foreach (var userId in request.UserIds)
        {
            var member = members?.Value?.FirstOrDefault(m =>
                m.AdditionalData.TryGetValue("userId", out var uid) && uid?.ToString() == userId);
            if (member?.Id is not null)
                await client.Teams[request.TeamId].Members[member.Id].DeleteAsync(cancellationToken: cancellationToken);
        }
        return new TeamsOperationResult(null, true);
    }

    public async Task<TeamsOperationResult> SendAdaptiveCardAsync(
        TeamsAdaptiveCardRequest request, string accessToken, CancellationToken cancellationToken = default)
    {
        var content = $"<attachment id=\"card\">{request.CardJson}</attachment>";
        if (request.IsChannel)
            return await SendChannelMessageAsync(
                new TeamsChannelMessageRequest(request.TargetId, request.TargetId, content), accessToken, cancellationToken);
        return await SendChatMessageAsync(new TeamsChatMessageRequest(request.TargetId, content), accessToken, cancellationToken);
    }

    public Task<TeamsOperationResult> SendNotificationAsync(
        TeamsNotificationRequest request, string accessToken, CancellationToken cancellationToken = default)
    {
        var content = $"**{request.NotificationType}**\n\n{request.Message}";
        return SendChatMessageAsync(new TeamsChatMessageRequest(request.TargetId, content), accessToken, cancellationToken);
    }
}
