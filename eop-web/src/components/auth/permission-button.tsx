"use client";

import type { ComponentProps } from "react";

import { Button } from "@/components/ui/button";
import { usePermission } from "@/hooks/use-permission";

type PermissionButtonProps = ComponentProps<typeof Button> & {
  permission: string | string[];
};

export function PermissionButton({ permission, children, ...props }: PermissionButtonProps) {
  const allowed = usePermission(permission);
  if (!allowed) {
    return null;
  }

  return <Button {...props}>{children}</Button>;
}
