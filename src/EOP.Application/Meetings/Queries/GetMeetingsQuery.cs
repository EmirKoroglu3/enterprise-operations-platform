using EOP.Application.Administration.Common;

using EOP.Application.Common.Models;

using EOP.Application.Meetings.Models;

using EOP.Domain.Meetings.Enums;

using EOP.SharedKernel.Results;

using FluentValidation;

using MediatR;



namespace EOP.Application.Meetings.Queries;



public sealed record GetMeetingsQuery(

    int PageNumber,

    int PageSize,

    string? Search = null,

    MeetingStatus? Status = null,

    DateTimeOffset? StartFrom = null,

    DateTimeOffset? StartTo = null,

    MeetingListSort Sort = MeetingListSort.StartAtDesc)

    : IRequest<Result<PaginatedList<MeetingListItemDto>>>;



public sealed class GetMeetingsQueryValidator : AbstractValidator<GetMeetingsQuery>

{

    public GetMeetingsQueryValidator()

    {

        RuleFor(q => q.PageNumber).GreaterThan(0);

        RuleFor(q => q.PageSize).InclusiveBetween(1, 100);



        When(q => q.StartFrom.HasValue && q.StartTo.HasValue, () =>

        {

            RuleFor(q => q.StartTo).GreaterThan(q => q.StartFrom);

        });

    }

}



public sealed class GetMeetingsQueryHandler : IRequestHandler<GetMeetingsQuery, Result<PaginatedList<MeetingListItemDto>>>

{

    private readonly IMeetingService _service;



    public GetMeetingsQueryHandler(IMeetingService service) => _service = service;



    public Task<Result<PaginatedList<MeetingListItemDto>>> Handle(GetMeetingsQuery request, CancellationToken cancellationToken) =>

        _service.GetMeetingsAsync(

            new PaginationRequest(request.PageNumber, request.PageSize),

            new MeetingListFilter(

                request.Search,

                request.Status,

                request.StartFrom,

                request.StartTo,

                request.Sort),

            cancellationToken);

}


