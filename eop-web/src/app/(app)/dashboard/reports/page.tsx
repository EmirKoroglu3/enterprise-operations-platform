"use client";

import { useState } from "react";

import { DashboardNav } from "@/components/analytics/dashboard-nav";
import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { FormLayout, FormSection } from "@/components/layout/form-layout";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { useAnalyticsMutations, useScheduledReports } from "@/hooks/use-analytics";

import type { AnalyticsExportFormat, AnalyticsReportType, AnalyticsScheduleFrequency } from "@/types/analytics";

export default function ReportsDashboardPage() {
  const { data: scheduled } = useScheduledReports();
  const { exportReport, createScheduledReport } = useAnalyticsMutations();
  const [reportType, setReportType] = useState<AnalyticsReportType>("Task");
  const [format, setFormat] = useState<AnalyticsExportFormat>("Csv");
  const [scheduleName, setScheduleName] = useState("");
  const [frequency, setFrequency] = useState<AnalyticsScheduleFrequency>("Weekly");

  return (
    <DashboardLayout
      title="Raporlar"
      description="Anlık dışa aktarım ve zamanlanmış raporlar"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Analitik", href: "/dashboard" },
        { label: "Raporlar" },
      ]}
    >
      <div className="lg:col-span-12">
        <DashboardNav />
      </div>

      <DashboardWidget title="Dışa Aktar" className="lg:col-span-6">
        <FormLayout
          actions={
            <Button
              disabled={exportReport.isPending}
              onClick={() => exportReport.mutate({ reportType, format })}
            >
              İndir
            </Button>
          }
        >
          <FormSection title="Dışa Aktarım Ayarları">
            <div>
              <Label>Rapor Türü</Label>
              <Select value={reportType} onValueChange={(v) => setReportType(v as AnalyticsReportType)}>
                <SelectTrigger><SelectValue /></SelectTrigger>
                <SelectContent>
                  {["Meeting", "Decision", "Task", "Workflow", "Audit", "Notification", "Microsoft", "User"].map((t) => (
                    <SelectItem key={t} value={t}>{t}</SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>
            <div>
              <Label>Format</Label>
              <Select value={format} onValueChange={(v) => setFormat(v as AnalyticsExportFormat)}>
                <SelectTrigger><SelectValue /></SelectTrigger>
                <SelectContent>
                  <SelectItem value="Csv">CSV</SelectItem>
                  <SelectItem value="Excel">Excel</SelectItem>
                  <SelectItem value="Pdf">PDF</SelectItem>
                </SelectContent>
              </Select>
            </div>
          </FormSection>
        </FormLayout>
      </DashboardWidget>

      <DashboardWidget title="Zamanlanmış Rapor Oluştur" className="lg:col-span-6">
        <FormLayout
          actions={
            <Button
              disabled={!scheduleName || createScheduledReport.isPending}
              onClick={() => createScheduledReport.mutate({ name: scheduleName, reportType, format, frequency })}
            >
              Zamanla
            </Button>
          }
        >
          <FormSection title="Zamanlama">
            <Input placeholder="Rapor adı" value={scheduleName} onChange={(e) => setScheduleName(e.target.value)} />
            <Select value={frequency} onValueChange={(v) => setFrequency(v as AnalyticsScheduleFrequency)}>
              <SelectTrigger><SelectValue /></SelectTrigger>
              <SelectContent>
                <SelectItem value="Daily">Günlük</SelectItem>
                <SelectItem value="Weekly">Haftalık</SelectItem>
                <SelectItem value="Monthly">Aylık</SelectItem>
              </SelectContent>
            </Select>
          </FormSection>
        </FormLayout>
      </DashboardWidget>

      <DashboardWidget title="Zamanlanmış Raporlar" className="lg:col-span-12">
        <ActivityFeed
          items={(scheduled?.items ?? []).map((r) => ({
            id: r.id,
            title: r.name,
            description: `${r.frequency} · ${r.format}`,
          }))}
        />
      </DashboardWidget>
    </DashboardLayout>
  );
}
