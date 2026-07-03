import { useAuthStore } from "@/stores/auth-store";

export function usePermission(permission: string | string[]): boolean {
  const hasPermission = useAuthStore((s) => s.hasPermission);
  const hasAnyPermission = useAuthStore((s) => s.hasAnyPermission);

  if (Array.isArray(permission)) {
    return hasAnyPermission(permission);
  }

  return hasPermission(permission);
}

export function useAllPermissions(permissions: string[]): boolean {
  const hasPermission = useAuthStore((s) => s.hasPermission);
  return permissions.every((permission) => hasPermission(permission));
}
