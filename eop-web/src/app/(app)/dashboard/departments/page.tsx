"use client";

import { useState } from "react";

import { DashboardNav } from "@/components/analytics/dashboard-nav";
import { KpiCard } from "@/components/analytics/chart-widgets";
import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { FilterBar } from "@/components/layout/filter-bar";
import { Button } from "@/components/ui/button";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { EmptyState } from "@/components/ui/empty-state";
import { Input } from "@/components/ui/input";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { StatCard } from "@/components/ui/stat-card";
import { useDepartmentDashboard } from "@/hooks/use-analytics";

export default function DepartmentsDashboardPage() {
  const [departmentId, setDepartmentId] = useState("");
  const [activeId, setActiveId] = useState("");
  const { data, isLoading, refetch } = useDepartmentDashboard(activeId);

  return (
    <DashboardLayout
      title="Departman Panelleri"
      description="Departman yöneticileri için operasyonel görünürlük"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Analitik", href: "/dashboard" },
        { label: "Departman Panelleri" },
      ]}
    >
      <div className="space-y-6 lg:col-span-12">
        <DashboardNav />
        <FilterBar>
          <Input
            placeholder="Departman ID (GUID)"
            value={departmentId}
            onChange={(e) => setDepartmentId(e.target.value)}
            className="flex-1"
          />
          <Button
            onClick={() => {
              setActiveId(departmentId);
              void refetch();
            }}
          >
            Yükle
          </Button>
        </FilterBar>
      </div>

      {!activeId && (
        <div className="lg:col-span-12">
          <EmptyState
            title="Departman seçin"
            description="Görüntülemek için departman ID girin."
          />
        </div>
      )}

      {isLoading && activeId && (
        <div className="lg:col-span-12">
          <PageSkeleton rows={3} />
        </div>
      )}

      {data && (
        <>
          <div className="lg:col-span-12">
            <h2 className="text-xl font-semibold">{data.departmentName ?? data.departmentId}</h2>
          </div>
          {data.kpis.map((kpi) => (
            <KpiCard key={kpi.code} title={kpi.name} value={kpi.currentValue} />
          ))}
          <KpiCard title="Bekleyen Onay" value={data.pendingApprovals} />
          <DashboardWidget title="Toplantı Özeti" className="lg:col-span-12">
            <div className="grid grid-cols-3 gap-4 text-center">
              <StatCard title="Toplam" value={data.meetings.totalMeetings} />
              <StatCard title="Tamamlanan" value={data.meetings.completedMeetings} />
              <StatCard title="İptal" value={data.meetings.cancelledMeetings} />
            </div>
          </DashboardWidget>
        </>
      )}
    </DashboardLayout>
  );
}
