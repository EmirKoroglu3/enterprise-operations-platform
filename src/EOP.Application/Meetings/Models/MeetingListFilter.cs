using EOP.Domain.Meetings.Enums;



namespace EOP.Application.Meetings.Models;



public enum MeetingListSort

{

    StartAtAsc = 0,

    StartAtDesc = 1,

    TitleAsc = 2,

    TitleDesc = 3,

    PriorityDesc = 4

}



public sealed record MeetingListFilter(

    string? Search = null,

    MeetingStatus? Status = null,

    DateTimeOffset? StartFrom = null,

    DateTimeOffset? StartTo = null,

    MeetingListSort Sort = MeetingListSort.StartAtDesc);


