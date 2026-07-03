import { apiClient, apiClientBlob } from "@/lib/api/client";

import type {
  AnalyticsExportFormat,
  AnalyticsGlobalFilter,
  AnalyticsReportType,
  AnalyticsScheduleFrequency,
  AnalyticsSearchResult,
  AnalyticsWidgetCatalogItem,
  AnalyticsWidgetLayout,
  DepartmentDashboard,
  ExecutiveDashboard,
  PersonalDashboard,
  ScheduledReport,
} from "@/types/analytics";
import type { PaginatedList } from "@/types/microsoft";

function buildQuery(filter?: AnalyticsGlobalFilter): string {
  if (!filter) return "";
  const params = new URLSearchParams();
  if (filter.from) params.set("from", filter.from);
  if (filter.to) params.set("to", filter.to);
  if (filter.departmentId) params.set("departmentId", filter.departmentId);
  if (filter.companyId) params.set("companyId", filter.companyId);
  const qs = params.toString();
  return qs ? `?${qs}` : "";
}

export function getExecutiveDashboard(filter?: AnalyticsGlobalFilter) {
  return apiClient<ExecutiveDashboard>(`/api/analytics/executive${buildQuery(filter)}`);
}

export function getPersonalDashboard(filter?: AnalyticsGlobalFilter) {
  return apiClient<PersonalDashboard>(`/api/analytics/personal${buildQuery(filter)}`);
}

export function getDepartmentDashboard(departmentId: string, filter?: AnalyticsGlobalFilter) {
  return apiClient<DepartmentDashboard>(`/api/analytics/departments/${departmentId}${buildQuery(filter)}`);
}

export function getAnalyticsKpis(filter?: AnalyticsGlobalFilter) {
  return apiClient<import("@/types/analytics").AnalyticsKpi[]>(`/api/analytics/kpis${buildQuery(filter)}`);
}

export function getWidgetCatalog() {
  return apiClient<AnalyticsWidgetCatalogItem[]>("/api/analytics/widgets/catalog");
}

export function getWidgetLayout(dashboardId?: string) {
  const qs = dashboardId ? `?dashboardId=${dashboardId}` : "";
  return apiClient<AnalyticsWidgetLayout[]>(`/api/analytics/widgets/layout${qs}`);
}

export function saveWidgetLayout(body: {
  dashboardId: string;
  layoutJson: string;
  widgets: Omit<AnalyticsWidgetLayout, "widgetId"> & { widgetId?: string }[];
}) {
  return apiClient<void>("/api/analytics/widgets/layout", {
    method: "PUT",
    body: JSON.stringify(body),
    responseType: "void",
  });
}

export async function exportReport(body: {
  reportType: AnalyticsReportType;
  format: AnalyticsExportFormat;
  filter?: AnalyticsGlobalFilter;
}) {
  const blob = await apiClientBlob("/api/analytics/reports/export", {
    method: "POST",
    body: JSON.stringify(body),
  });
  const extension =
    body.format === "Excel" ? "xlsx" : body.format === "Pdf" ? "pdf" : "csv";
  const fileName = `report-${body.reportType}.${extension}`;
  const url = URL.createObjectURL(blob);
  const a = document.createElement("a");
  a.href = url;
  a.download = fileName;
  a.click();
  URL.revokeObjectURL(url);
}

export function createScheduledReport(body: {
  name: string;
  reportType: AnalyticsReportType;
  format: AnalyticsExportFormat;
  frequency: AnalyticsScheduleFrequency;
  filterJson?: string;
}) {
  return apiClient<string>("/api/analytics/reports/scheduled", {
    method: "POST",
    body: JSON.stringify(body),
  });
}

export function searchScheduledReports(pageNumber = 1, pageSize = 20) {
  return apiClient<PaginatedList<ScheduledReport>>(
    `/api/analytics/reports/scheduled?pageNumber=${pageNumber}&pageSize=${pageSize}`,
  );
}

export function searchAnalytics(q: string) {
  return apiClient<AnalyticsSearchResult>(`/api/analytics/search?q=${encodeURIComponent(q)}`);
}

export function invalidateAnalyticsCache() {
  return apiClient<void>("/api/analytics/cache/invalidate", {
    method: "POST",
    responseType: "void",
  });
}
