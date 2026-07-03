"use client";

import type { ReactNode } from "react";

import { usePermission } from "@/hooks/use-permission";

type PermissionGateProps = {
  permission: string | string[];
  children: ReactNode;
  fallback?: ReactNode;
};

export function PermissionGate({ permission, children, fallback = null }: PermissionGateProps) {
  const allowed = usePermission(permission);
  return allowed ? children : fallback;
}
