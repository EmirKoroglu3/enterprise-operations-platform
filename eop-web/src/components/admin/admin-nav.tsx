"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";

import { cn } from "@/lib/utils";
import { PERMISSIONS } from "@/lib/auth/permissions";
import { useAuthStore } from "@/stores/auth-store";

const ADMIN_LINKS = [
  { href: "/admin", label: "Dashboard", permission: null },
  { href: "/admin/users", label: "Kullanıcılar", permission: PERMISSIONS.admin.usersRead },
  { href: "/admin/roles", label: "Roller", permission: PERMISSIONS.admin.rolesManage },
  { href: "/admin/permissions", label: "İzinler", permission: PERMISSIONS.admin.permissionsManage },
  { href: "/admin/tenants", label: "Kiracılar", permission: PERMISSIONS.admin.tenantsManage },
  { href: "/admin/organization", label: "Organizasyon", permission: PERMISSIONS.admin.organizationRead },
  { href: "/admin/audit", label: "Denetim", permission: PERMISSIONS.admin.auditRead },
  { href: "/admin/settings", label: "Ayarlar", permission: PERMISSIONS.admin.settingsManage },
  {
    href: "/admin/notification-templates",
    label: "Şablonlar",
    permission: PERMISSIONS.admin.notificationsManage,
  },
  { href: "/admin/files", label: "Dosyalar", permission: PERMISSIONS.admin.filesRead },
] as const;

export function AdminNav() {
  const pathname = usePathname();
  const hasPermission = useAuthStore((s) => s.hasPermission);

  const links = ADMIN_LINKS.filter(
    (l) => !l.permission || hasPermission(l.permission),
  );

  if (links.length <= 1) return null;

  return (
    <nav
      aria-label="Yönetim modülleri"
      className="flex gap-1 overflow-x-auto rounded-xl border bg-card/70 p-1 elevation-sm"
    >
      {links.map((link) => {
        const active =
          link.href === "/admin"
            ? pathname === "/admin"
            : pathname === link.href || pathname.startsWith(`${link.href}/`);
        return (
          <Link
            key={link.href}
            href={link.href}
            className={cn(
              "shrink-0 rounded-lg px-3 py-2 text-sm font-medium transition-colors",
              active
                ? "bg-primary text-primary-foreground"
                : "text-muted-foreground hover:bg-muted hover:text-foreground",
            )}
          >
            {link.label}
          </Link>
        );
      })}
    </nav>
  );
}
