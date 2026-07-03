export type AnalyticsChartType =
  | "Line"
  | "Bar"
  | "Area"
  | "Pie"
  | "Donut"
  | "StackedBar"
  | "HeatMap"
  | "Timeline"
  | "CalendarHeatmap";

export type AnalyticsExportFormat = "Pdf" | "Excel" | "Csv";

export type AnalyticsReportType =
  | "Meeting"
  | "Decision"
  | "Task"
  | "Workflow"
  | "Department"
  | "User"
  | "Audit"
  | "Notification"
  | "Microsoft";

export type AnalyticsScheduleFrequency = "Daily" | "Weekly" | "Monthly";

export type AnalyticsGlobalFilter = {
  from?: string;
  to?: string;
  departmentId?: string;
  companyId?: string;
  branchId?: string;
  teamId?: string;
  userId?: string;
};

export type AnalyticsDataPoint = { label: string; value: number; timestamp?: string };

export type AnalyticsKpi = {
  code: string;
  name: string;
  currentValue: number;
  targetValue?: number;
  trendPercent?: number;
  period: string;
  isOnTarget: boolean;
};

export type AnalyticsChartSeries = {
  name: string;
  chartType: AnalyticsChartType;
  points: AnalyticsDataPoint[];
};

export type MeetingAnalytics = {
  totalMeetings: number;
  completedMeetings: number;
  cancelledMeetings: number;
  averageDurationMinutes: number;
  meetingTrends: AnalyticsDataPoint[];
};

export type IdentityAnalytics = {
  activeUsers: number;
  dailyLogins: number;
  loginTrend: AnalyticsDataPoint[];
};

export type ExecutiveDashboard = {
  meetings: MeetingAnalytics;
  decisions: Record<string, unknown>;
  tasks: Record<string, unknown>;
  workflows: Record<string, unknown>;
  notifications: Record<string, unknown>;
  documents: Record<string, unknown>;
  jobs: Record<string, unknown>;
  microsoft: Record<string, unknown>;
  identity: IdentityAnalytics;
  kpis: AnalyticsKpi[];
  charts: AnalyticsChartSeries[];
  generatedAt: string;
};

export type PersonalMeetingItem = {
  id: string;
  title: string;
  startAt: string;
  endAt: string;
  status: string;
};

export type PersonalDashboard = {
  myMeetings: PersonalMeetingItem[];
  myTasks: Record<string, unknown>[];
  myDecisions: Record<string, unknown>[];
  pendingApprovals: number;
  unreadNotifications: number;
  recentDocuments: Record<string, unknown>[];
  upcomingMeetings: PersonalMeetingItem[];
  workload: { assignedCount: number; inProgressCount: number; dueThisWeekCount: number };
  generatedAt: string;
};

export type DepartmentDashboard = {
  departmentId?: string;
  departmentName?: string;
  tasks: Record<string, unknown>;
  decisions: Record<string, unknown>;
  meetings: MeetingAnalytics;
  pendingApprovals: number;
  kpis: AnalyticsKpi[];
  generatedAt: string;
};

export type AnalyticsWidgetCatalogItem = {
  widgetType: string;
  title: string;
  category: string;
  description: string;
  defaultChartType?: AnalyticsChartType;
  requiredPermissions: string[];
};

export type AnalyticsWidgetLayout = {
  widgetId: string;
  widgetType: string;
  title: string;
  configurationJson: string;
  displayOrder: number;
  isPinned: boolean;
  isHidden: boolean;
  width: number;
  height: number;
  layoutX: number;
  layoutY: number;
};

export type ScheduledReport = {
  id: string;
  name: string;
  reportType: AnalyticsReportType;
  format: AnalyticsExportFormat;
  frequency: AnalyticsScheduleFrequency;
  isActive: boolean;
  lastRunAt?: string;
  createdAt: string;
};

export type AnalyticsSearchResult = {
  dashboards: { id: string; title: string; category: string; url?: string }[];
  widgets: { id: string; title: string; category: string; url?: string }[];
  reports: { id: string; title: string; category: string; url?: string }[];
};

export type AnalyticsLiveUpdate = {
  widgetType: string;
  metricKey: string;
  value: number;
  timestamp: string;
};
