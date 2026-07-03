"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import {
  BarChart3,
  Bell,
  CalendarDays,
  CheckSquare,
  ChevronLeft,
  Cloud,
  FileText,
  Gavel,
  LayoutDashboard,
  LogOut,
  Menu,
  Search,
  Shield,
  Timer,
  Users,
  Video,
  Workflow,
} from "lucide-react";

import { Breadcrumbs, type BreadcrumbItem } from "@/components/layout/breadcrumbs";
import { Button } from "@/components/ui/button";
import { logoutSession } from "@/lib/api/client";
import { NAV_PERMISSIONS } from "@/lib/auth/nav-permissions";
import { ADMIN_NAV_PERMISSIONS } from "@/lib/auth/permissions";
import { APP_NAME } from "@/lib/constants";
import { cn } from "@/lib/utils";
import { useAuthStore } from "@/stores/auth-store";
import { useUiStore } from "@/stores/ui-store";

type NavItem = {
  href: string;
  label: string;
  icon: React.ComponentType<{ className?: string }>;
  permissions: readonly string[];
  match?: (pathname: string) => boolean;
};

type NavGroup = {
  label: string;
  items: NavItem[];
};

const navGroups: NavGroup[] = [
  {
    label: "Genel",
    items: [
      {
        href: "/dashboard",
        label: "Analitik",
        icon: BarChart3,
        permissions: NAV_PERMISSIONS.dashboard,
        match: (p) => p.startsWith("/dashboard"),
      },
      {
        href: "/search",
        label: "Arama",
        icon: Search,
        permissions: NAV_PERMISSIONS.search,
        match: (p) => p.startsWith("/search"),
      },
      {
        href: "/notifications",
        label: "Bildirimler",
        icon: Bell,
        permissions: NAV_PERMISSIONS.notifications,
        match: (p) => p.startsWith("/notifications"),
      },
    ],
  },
  {
    label: "Toplantı Yönetimi",
    items: [
      {
        href: "/meetings",
        label: "Toplantılar",
        icon: Video,
        permissions: NAV_PERMISSIONS.meetings,
        match: (p) => p.startsWith("/meetings") && !p.startsWith("/meetings/calendar"),
      },
      {
        href: "/meetings/calendar",
        label: "Takvim",
        icon: CalendarDays,
        permissions: NAV_PERMISSIONS.meetings,
        match: (p) => p.startsWith("/meetings/calendar"),
      },
      { href: "/decisions", label: "Kararlar", icon: Gavel, permissions: NAV_PERMISSIONS.decisions, match: (p) => p.startsWith("/decisions") },
      { href: "/tasks", label: "Görevler", icon: CheckSquare, permissions: NAV_PERMISSIONS.tasks, match: (p) => p.startsWith("/tasks") },
      { href: "/documents", label: "Belgeler", icon: FileText, permissions: NAV_PERMISSIONS.documents, match: (p) => p.startsWith("/documents") },
    ],
  },
  {
    label: "Otomasyon",
    items: [
      { href: "/workflows", label: "İş Akışları", icon: Workflow, permissions: NAV_PERMISSIONS.workflows, match: (p) => p.startsWith("/workflows") },
      { href: "/jobs", label: "Arka Plan İşleri", icon: Timer, permissions: NAV_PERMISSIONS.jobs, match: (p) => p.startsWith("/jobs") },
    ],
  },
  {
    label: "Entegrasyonlar",
    items: [
      { href: "/microsoft", label: "Microsoft 365", icon: Cloud, permissions: NAV_PERMISSIONS.microsoft, match: (p) => p.startsWith("/microsoft") },
    ],
  },
  {
    label: "Yönetim",
    items: [
      {
        href: "/admin",
        label: "Yönetim",
        icon: Shield,
        permissions: ADMIN_NAV_PERMISSIONS,
        match: (p) => p.startsWith("/admin"),
      },
    ],
  },
];

const routeLabels: Record<string, string> = {
  dashboard: "Analitik",
  search: "Arama",
  meetings: "Toplantılar",
  calendar: "Takvim",
  decisions: "Kararlar",
  tasks: "Görevler",
  workflows: "İş Akışları",
  designer: "Tasarımcı",
  templates: "Şablonlar",
  library: "Kütüphane",
  simulator: "Simülatör",
  versions: "Versiyonlar",
  approvals: "Onay Kuyruğu",
  executions: "Çalıştırmalar",
  jobs: "Arka Plan İşleri",
  notifications: "Bildirimler",
  documents: "Belgeler",
  microsoft: "Microsoft 365",
  advanced: "Gelişmiş Arama",
  history: "Geçmiş",
  admin: "Yönetim",
};

function buildBreadcrumbs(pathname: string): BreadcrumbItem[] {
  const segments = pathname.split("/").filter(Boolean);
  if (segments.length === 0) return [{ label: "Ana Sayfa" }];

  const items: BreadcrumbItem[] = [{ label: "Ana Sayfa", href: "/dashboard" }];
  let path = "";

  for (let i = 0; i < segments.length; i++) {
    const segment = segments[i];
    path += `/${segment}`;
    const isLast = i === segments.length - 1;
    const isGuid = /^[0-9a-f-]{36}$/i.test(segment);

    const label = isGuid
      ? "Detay"
      : routeLabels[segment] ?? segment.charAt(0).toUpperCase() + segment.slice(1);

    items.push({
      label,
      href: isLast ? undefined : path,
    });
  }

  return items;
}

type AppShellProps = {
  children: React.ReactNode;
};

export function AppShell({ children }: AppShellProps) {
  const pathname = usePathname();
  const sidebarOpen = useUiStore((s) => s.sidebarOpen);
  const toggleSidebar = useUiStore((s) => s.toggleSidebar);
  const setSidebarOpen = useUiStore((s) => s.setSidebarOpen);
  const email = useAuthStore((s) => s.email);
  const hasAnyPermission = useAuthStore((s) => s.hasAnyPermission);

  const visibleNavGroups = navGroups
    .map((group) => ({
      ...group,
      items: group.items.filter((item) => hasAnyPermission([...item.permissions])),
    }))
    .filter((group) => group.items.length > 0);

  const breadcrumbs = buildBreadcrumbs(pathname);
  const isDesigner = pathname.startsWith("/workflows/designer");

  return (
    <div className="app-canvas flex min-h-screen">
      <aside
        className={cn(
          "glass-panel fixed inset-y-0 left-0 z-40 flex w-[260px] flex-col border-r transition-transform duration-200 ease-out lg:static lg:translate-x-0",
          sidebarOpen ? "translate-x-0" : "-translate-x-full",
        )}
      >
        <div className="flex h-16 items-center gap-3 border-b px-5">
          <div className="flex h-9 w-9 items-center justify-center rounded-lg bg-primary text-primary-foreground shadow-sm">
            <LayoutDashboard className="h-5 w-5" />
          </div>
          <div className="min-w-0">
            <p className="truncate text-sm font-semibold leading-none">{APP_NAME}</p>
            <p className="truncate text-xs text-muted-foreground">Enterprise Platform</p>
          </div>
          <Button
            variant="ghost"
            size="icon"
            className="ml-auto shrink-0 lg:hidden"
            aria-label="Kenar çubuğunu kapat"
            onClick={() => setSidebarOpen(false)}
          >
            <ChevronLeft className="h-5 w-5" />
          </Button>
        </div>

        <nav className="flex-1 overflow-y-auto px-3 py-4" aria-label="Ana menü">
          {visibleNavGroups.map((group) => (
            <div key={group.label} className="mb-5">
              <p className="mb-2 px-3 text-[11px] font-semibold uppercase tracking-wider text-muted-foreground/70">
                {group.label}
              </p>
              <div className="space-y-0.5">
                {group.items.map((item) => {
                  const Icon = item.icon;
                  const active = item.match ? item.match(pathname) : pathname === item.href;

                  return (
                    <Link
                      key={item.href}
                      href={item.href}
                      onClick={() => setSidebarOpen(false)}
                      className={cn(
                        "flex items-center gap-3 rounded-lg px-3 py-2 text-sm font-medium transition-all",
                        active
                          ? "bg-primary text-primary-foreground shadow-sm"
                          : "text-muted-foreground hover:bg-accent hover:text-accent-foreground",
                      )}
                    >
                      <Icon className="h-4 w-4 shrink-0" />
                      <span className="truncate">{item.label}</span>
                    </Link>
                  );
                })}
              </div>
            </div>
          ))}
        </nav>

        <div className="border-t p-4">
          <div className="mb-3 flex items-center gap-2 rounded-lg bg-muted/50 px-3 py-2 text-sm text-muted-foreground">
            <Users className="h-4 w-4 shrink-0" />
            <span className="truncate">{email ?? "Kullanıcı"}</span>
          </div>
          <Button
            variant="outline"
            size="sm"
            className="w-full gap-2"
            onClick={() => {
              void logoutSession().finally(() => {
                window.location.href = "/login";
              });
            }}
          >
            <LogOut className="h-4 w-4" />
            Çıkış
          </Button>
        </div>
      </aside>

      {sidebarOpen && (
        <button
          type="button"
          aria-label="Menüyü kapat"
          className="fixed inset-0 z-30 bg-black/40 backdrop-blur-[1px] lg:hidden"
          onClick={toggleSidebar}
        />
      )}

      <div className="flex min-h-screen min-w-0 flex-1 flex-col">
        <header className="glass-panel sticky top-0 z-20 flex h-14 items-center gap-4 border-b px-4 lg:px-6">
          <Button
            variant="ghost"
            size="icon"
            className="shrink-0 lg:hidden"
            aria-label="Menüyü aç"
            onClick={toggleSidebar}
          >
            <Menu className="h-5 w-5" />
          </Button>

          {!isDesigner && breadcrumbs.length > 1 && (
            <Breadcrumbs items={breadcrumbs} className="hidden min-w-0 flex-1 sm:flex" />
          )}

          <div className="flex flex-1 items-center justify-end gap-2">
            <Button variant="outline" size="sm" className="hidden gap-2 sm:flex" asChild>
              <Link href="/search">
                <Search className="h-4 w-4" />
                Ara
              </Link>
            </Button>
          </div>
        </header>

        <main
          className={cn(
            "flex-1 animate-fade-in",
            isDesigner ? "p-0" : "p-4 lg:p-6 xl:p-8",
          )}
        >
          {children}
        </main>
      </div>
    </div>
  );
}
