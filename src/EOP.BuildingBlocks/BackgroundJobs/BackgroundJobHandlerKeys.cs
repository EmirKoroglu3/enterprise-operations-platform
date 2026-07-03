namespace EOP.BuildingBlocks.BackgroundJobs;



public static class BackgroundJobHandlerKeys

{

    public static class Workflow

    {

        public const string Timeout = "workflow.timeout";

        public const string Reminder = "workflow.reminder";

        public const string Escalation = "workflow.escalation";

        public const string AutoApprove = "workflow.auto-approve";

        public const string AutoReject = "workflow.auto-reject";

        public const string DelayedTransition = "workflow.delayed-transition";

    }



    public static class Sla

    {

        public const string Timer = "sla.timer";

        public const string Overdue = "sla.overdue";

        public const string Escalation = "sla.escalation";

        public const string Reminder = "sla.reminder";

    }



    public static class Notification

    {

        public const string Email = "notification.email";

        public const string Teams = "notification.teams";

        public const string SignalR = "notification.signalr";

        public const string Sms = "notification.sms";

        public const string Webhook = "notification.webhook";

        public const string InApp = "notification.inapp";

        public const string Push = "notification.push";

    }



    public static bool IsWorkflowHandler(string handlerKey) =>

        handlerKey.StartsWith("workflow.", StringComparison.Ordinal);



    public static bool IsSlaHandler(string handlerKey) =>

        handlerKey.StartsWith("sla.", StringComparison.Ordinal);



    public static bool IsNotificationHandler(string handlerKey) =>

        handlerKey.StartsWith("notification.", StringComparison.Ordinal);



    public static class Microsoft

    {

        public const string Sync = "microsoft.sync";

        public const string MailDelivery = "microsoft.mail";

        public const string TokenRefresh = "microsoft.token-refresh";

    }



    public static bool IsMicrosoftHandler(string handlerKey) =>

        handlerKey.StartsWith("microsoft.", StringComparison.Ordinal);



    public static class Analytics

    {

        public const string ScheduledReport = "analytics.report";

    }



    public static bool IsAnalyticsHandler(string handlerKey) =>

        handlerKey.StartsWith("analytics.", StringComparison.Ordinal);



    public static class Search

    {

        public const string Incremental = "search.index.incremental";

        public const string FullRebuild = "search.index.full-rebuild";

        public const string Repair = "search.index.repair";

        public const string Cleanup = "search.index.cleanup";

    }



    public static bool IsSearchHandler(string handlerKey) =>

        handlerKey.StartsWith("search.", StringComparison.Ordinal);

}

