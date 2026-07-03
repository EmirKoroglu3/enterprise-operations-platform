"use client";

import {
  BarChart3,
  FileBarChart,
  Grid3x3,
  LayoutDashboard,
  Settings,
  Users,
} from "lucide-react";

import { DashboardNav } from "@/components/analytics/dashboard-nav";
import { DashboardLayout } from "@/components/layout/dashboard-layout";
import { QuickActions } from "@/components/layout/quick-actions";
import { DASHBOARD_NAV_PERMISSIONS } from "@/lib/auth/permissions";

const hubItems = [
  {
    href: "/dashboard/executive",
    title: "Yönetici Paneli",
    description: "KPI, trend ve çapraz modül metrikleri",
    icon: BarChart3,
    permission: DASHBOARD_NAV_PERMISSIONS.executive,
  },
  {
    href: "/dashboard/personal",
    title: "Kişisel Panel",
    description: "Görevler, toplantılar ve onaylarınız",
    icon: LayoutDashboard,
    permission: DASHBOARD_NAV_PERMISSIONS.personal,
  },
  {
    href: "/dashboard/departments",
    title: "Departman Paneli",
    description: "Departman verimliliği ve iş yükü",
    icon: Users,
    permission: DASHBOARD_NAV_PERMISSIONS.departments,
  },
  {
    href: "/dashboard/reports",
    title: "Raporlar",
    description: "PDF, Excel ve CSV dışa aktarım",
    icon: FileBarChart,
    permission: DASHBOARD_NAV_PERMISSIONS.reports,
  },
  {
    href: "/dashboard/widgets",
    title: "Widget Kataloğu",
    description: "Özelleştirilebilir widget çerçevesi",
    icon: Grid3x3,
    permission: DASHBOARD_NAV_PERMISSIONS.widgets,
  },
  {
    href: "/dashboard/settings",
    title: "Ayarlar",
    description: "Filtreler, canlı güncelleme ve düzen",
    icon: Settings,
    permission: DASHBOARD_NAV_PERMISSIONS.settings,
  },
];

export default function DashboardHomePage() {
  return (
    <DashboardLayout
      title="Kurumsal Analitik"
      description="Merkezi iş zekası ve operasyonel görünürlük platformu"
      breadcrumbs={[{ label: "Ana Sayfa" }, { label: "Analitik" }]}
    >
      <div className="lg:col-span-12">
        <DashboardNav />
      </div>
      <div className="lg:col-span-12">
        <QuickActions items={hubItems} className="sm:grid-cols-2 lg:grid-cols-3" />
      </div>
    </DashboardLayout>
  );
}
