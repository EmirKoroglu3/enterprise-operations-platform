import type { ReactNode } from "react";

import { cn } from "@/lib/utils";
import { FormActions } from "@/components/layout/form-actions";

type FormLayoutProps = {
  children: ReactNode;
  className?: string;
  actions?: ReactNode;
};

export function FormLayout({ children, actions, className }: FormLayoutProps) {
  return (
    <div className={cn("space-y-6", className)}>
      {children}
      {actions ? (
        <FormActions>{actions}</FormActions>
      ) : null}
    </div>
  );
}

type FormSectionProps = {
  title: string;
  description?: string;
  children: ReactNode;
  className?: string;
};

export function FormSection({ title, description, children, className }: FormSectionProps) {
  return (
    <section className={cn("rounded-xl border bg-card p-5 elevation-sm", className)}>
      <div className="mb-4">
        <h2 className="text-base font-semibold">{title}</h2>
        {description ? <p className="mt-1 text-sm text-muted-foreground">{description}</p> : null}
      </div>
      <div className="grid gap-4">{children}</div>
    </section>
  );
}

