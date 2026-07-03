"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";

import { DASHBOARD_NAV_PERMISSIONS } from "@/lib/auth/permissions";
import { useAuthStore } from "@/stores/auth-store";
import { cn } from "@/lib/utils";

const links = [
  { href: "/dashboard", label: "Genel Bakış", permissions: DASHBOARD_NAV_PERMISSIONS.overview },
  { href: "/dashboard/executive", label: "Yönetici", permissions: DASHBOARD_NAV_PERMISSIONS.executive },
  { href: "/dashboard/personal", label: "Kişisel", permissions: DASHBOARD_NAV_PERMISSIONS.personal },
  { href: "/dashboard/departments", label: "Departmanlar", permissions: DASHBOARD_NAV_PERMISSIONS.departments },
  { href: "/dashboard/reports", label: "Raporlar", permissions: DASHBOARD_NAV_PERMISSIONS.reports },
  { href: "/dashboard/widgets", label: "Widget'lar", permissions: DASHBOARD_NAV_PERMISSIONS.widgets },
  { href: "/dashboard/settings", label: "Ayarlar", permissions: DASHBOARD_NAV_PERMISSIONS.settings },
] as const;

export function DashboardNav() {
  const pathname = usePathname();
  const hasAnyPermission = useAuthStore((s) => s.hasAnyPermission);

  const visibleLinks = links.filter((link) => hasAnyPermission([...link.permissions]));

  if (visibleLinks.length === 0) {
    return null;
  }

  return (
    <nav className="flex flex-wrap gap-2 border-b pb-4">
      {visibleLinks.map((link) => (
        <Link
          key={link.href}
          href={link.href}
          className={cn(
            "rounded-md px-3 py-1.5 text-sm font-medium transition-colors",
            pathname === link.href
              ? "bg-primary text-primary-foreground"
              : "bg-muted text-muted-foreground hover:bg-accent",
          )}
        >
          {link.label}
        </Link>
      ))}
    </nav>
  );
}
