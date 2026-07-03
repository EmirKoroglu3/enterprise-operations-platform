using EOP.BuildingBlocks.Authorization;

using EOP.Domain.Meetings.Entities;

using EOP.Domain.Meetings.Enums;

using EOP.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;



namespace EOP.Infrastructure.Meetings;



internal sealed class MeetingAuthorizationHelper

{

    public const string ReadPermission = "meetings.read";

    public const string CreatePermission = "meetings.create";

    public const string UpdatePermission = "meetings.update";

    public const string DeletePermission = "meetings.delete";

    public const string PublishPermission = "meetings.publish";

    public const string ManagePermission = "meetings.manage";



    private readonly ApplicationDbContext _dbContext;

    private readonly IPermissionService _permissionService;



    public MeetingAuthorizationHelper(ApplicationDbContext dbContext, IPermissionService permissionService)

    {

        _dbContext = dbContext;

        _permissionService = permissionService;

    }



    public Task<bool> HasManagePermissionAsync(Guid userId, Guid tenantId, CancellationToken cancellationToken) =>

        _permissionService.HasPermissionAsync(userId, tenantId, ManagePermission, cancellationToken);



    public Task<bool> HasReadPermissionAsync(Guid userId, Guid tenantId, CancellationToken cancellationToken) =>

        _permissionService.HasPermissionAsync(userId, tenantId, ReadPermission, cancellationToken);



    public async Task<bool> CanReadMeetingAsync(

        Meeting meeting,

        Guid userId,

        Guid tenantId,

        CancellationToken cancellationToken)

    {

        if (await HasManagePermissionAsync(userId, tenantId, cancellationToken))

        {

            return true;

        }



        if (meeting.OrganizerUserId == userId)

        {

            return true;

        }



        if (await IsDirectParticipantAsync(meeting.Id, userId, cancellationToken))

        {

            return true;

        }



        var departmentIds = await GetUserDepartmentIdsAsync(userId, tenantId, cancellationToken);

        if (meeting.DepartmentId.HasValue && departmentIds.Contains(meeting.DepartmentId.Value))

        {

            return true;

        }



        if (await IsDepartmentParticipantAsync(meeting.Id, departmentIds, cancellationToken))

        {

            return true;

        }



        var roleIds = await GetUserRoleIdsAsync(userId, tenantId, cancellationToken);

        if (await IsRoleParticipantAsync(meeting.Id, roleIds, cancellationToken))

        {

            return true;

        }



        return meeting.Status == MeetingStatus.Published &&

               await HasReadPermissionAsync(userId, tenantId, cancellationToken);

    }



    public async Task<bool> CanManageMeetingAsync(

        Meeting meeting,

        Guid userId,

        Guid tenantId,

        CancellationToken cancellationToken)

    {

        if (await HasManagePermissionAsync(userId, tenantId, cancellationToken))

        {

            return true;

        }



        return meeting.OrganizerUserId == userId &&

               await _permissionService.HasPermissionAsync(userId, tenantId, UpdatePermission, cancellationToken);

    }



    public async Task<bool> CanActOnParticipantAsync(

        Meeting meeting,

        MeetingParticipant participant,

        Guid userId,

        Guid tenantId,

        CancellationToken cancellationToken)

    {

        if (await CanManageMeetingAsync(meeting, userId, tenantId, cancellationToken))

        {

            return true;

        }



        var departmentIds = await GetUserDepartmentIdsAsync(userId, tenantId, cancellationToken);

        var roleIds = await GetUserRoleIdsAsync(userId, tenantId, cancellationToken);



        return participant.CanBeActedOnBy(userId, departmentIds, roleIds);

    }



    public async Task<IReadOnlyList<Guid>> GetUserDepartmentIdsAsync(

        Guid userId,

        Guid tenantId,

        CancellationToken cancellationToken)

    {

        return await _dbContext.UserOrganizationAssignments

            .Where(assignment => assignment.UserId == userId && assignment.TenantId == tenantId)

            .Where(assignment => assignment.DepartmentId != null)

            .Select(assignment => assignment.DepartmentId!.Value)

            .Distinct()

            .ToListAsync(cancellationToken);

    }



    public async Task<IReadOnlyList<Guid>> GetUserRoleIdsAsync(

        Guid userId,

        Guid tenantId,

        CancellationToken cancellationToken)

    {

        return await _dbContext.UserRoleAssignments

            .Where(assignment => assignment.UserId == userId && assignment.TenantId == tenantId)

            .Select(assignment => assignment.RoleId)

            .Distinct()

            .ToListAsync(cancellationToken);

    }



    public async Task<bool> IsDirectParticipantAsync(

        Guid meetingId,

        Guid userId,

        CancellationToken cancellationToken)

    {

        return await _dbContext.MeetingParticipants

            .AnyAsync(

                participant => participant.MeetingId == meetingId &&

                               participant.Source == ParticipantSource.User &&

                               participant.UserId == userId,

                cancellationToken);

    }



    private async Task<bool> IsDepartmentParticipantAsync(

        Guid meetingId,

        IReadOnlyCollection<Guid> departmentIds,

        CancellationToken cancellationToken)

    {

        if (departmentIds.Count == 0)

        {

            return false;

        }



        return await _dbContext.MeetingParticipants

            .AnyAsync(

                participant => participant.MeetingId == meetingId &&

                               participant.Source == ParticipantSource.Department &&

                               participant.DepartmentId != null &&

                               departmentIds.Contains(participant.DepartmentId.Value),

                cancellationToken);

    }



    private async Task<bool> IsRoleParticipantAsync(

        Guid meetingId,

        IReadOnlyCollection<Guid> roleIds,

        CancellationToken cancellationToken)

    {

        if (roleIds.Count == 0)

        {

            return false;

        }



        return await _dbContext.MeetingParticipants

            .AnyAsync(

                participant => participant.MeetingId == meetingId &&

                               participant.Source == ParticipantSource.Role &&

                               participant.AuthorizationRoleId != null &&

                               roleIds.Contains(participant.AuthorizationRoleId.Value),

                cancellationToken);

    }



    public IQueryable<Meeting> ApplyReadAccessFilter(

        IQueryable<Meeting> query,

        Guid userId,

        Guid tenantId,

        bool hasManagePermission,

        bool hasReadPermission,

        IReadOnlyCollection<Guid> departmentIds,

        IReadOnlyCollection<Guid> roleIds)

    {

        if (hasManagePermission)

        {

            return query;

        }



        return query.Where(meeting =>

            meeting.OrganizerUserId == userId ||

            meeting.Participants.Any(participant =>

                participant.Source == ParticipantSource.User && participant.UserId == userId) ||

            (meeting.DepartmentId != null && departmentIds.Contains(meeting.DepartmentId.Value)) ||

            meeting.Participants.Any(participant =>

                participant.Source == ParticipantSource.Department &&

                participant.DepartmentId != null &&

                departmentIds.Contains(participant.DepartmentId.Value)) ||

            meeting.Participants.Any(participant =>

                participant.Source == ParticipantSource.Role &&

                participant.AuthorizationRoleId != null &&

                roleIds.Contains(participant.AuthorizationRoleId.Value)) ||

            (hasReadPermission && meeting.Status == MeetingStatus.Published));

    }



    public static IQueryable<Meeting> ApplyVisibleCalendarStatusFilter(IQueryable<Meeting> query) =>

        query.Where(meeting =>

            meeting.Status == MeetingStatus.Published ||

            meeting.Status == MeetingStatus.Completed);

}


