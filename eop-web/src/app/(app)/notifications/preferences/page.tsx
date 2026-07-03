"use client";

import Link from "next/link";
import { useState } from "react";

import { FormLayout, FormSection } from "@/components/layout/form-layout";
import { ListLayout } from "@/components/layout/list-layout";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { ErrorState } from "@/components/ui/error-state";
import { Label } from "@/components/ui/label";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import {
  useNotificationMutations,
  useNotificationPreferences,
} from "@/hooks/use-notifications";
import {
  notificationChannelLabels,
  notificationDeliveryModeLabels,
  notificationPriorityLabels,
  workingDayOptions,
} from "@/lib/notification-labels";
import {
  NotificationChannelType,
  NotificationDeliveryMode,
  NotificationPriority,
  type NotificationUserPreference,
} from "@/types/notifications";

function NotificationPreferencesForm({ data }: { data: NotificationUserPreference }) {
  const mutations = useNotificationMutations();

  const [enabledChannels, setEnabledChannels] = useState(data.enabledChannels);
  const [deliveryMode, setDeliveryMode] = useState(data.deliveryMode);
  const [workingDaysBitmask, setWorkingDaysBitmask] = useState(data.workingDaysBitmask);
  const [minPriority, setMinPriority] = useState(data.minPriorityForInstant);

  const toggleChannel = (ch: NotificationChannelType) => {
    setEnabledChannels((prev) =>
      prev.includes(ch) ? prev.filter((c) => c !== ch) : [...prev, ch],
    );
  };

  const toggleDay = (bit: number) => {
    setWorkingDaysBitmask((prev) => (prev & bit ? prev & ~bit : prev | bit));
  };

  const save = async () => {
    await mutations.updatePreferences.mutateAsync({
      enabledChannels,
      deliveryMode,
      quietHoursStart: data.quietHoursStart ?? null,
      quietHoursEnd: data.quietHoursEnd ?? null,
      workingDaysBitmask,
      minPriorityForInstant: minPriority,
      digestTimeUtc: data.digestTimeUtc ?? null,
      isActive: true,
    });
  };

  return (
    <FormLayout
      actions={
        <Button onClick={() => void save()} disabled={mutations.updatePreferences.isPending}>
          Kaydet
        </Button>
      }
    >
      <FormSection title="Etkin Kanallar">
        <div className="flex flex-wrap gap-2">
          {Object.entries(notificationChannelLabels).map(([key, label]) => {
            const ch = Number(key) as NotificationChannelType;
            const active = enabledChannels.includes(ch);
            return (
              <Button
                key={key}
                type="button"
                size="sm"
                variant={active ? "default" : "outline"}
                onClick={() => toggleChannel(ch)}
              >
                {label}
              </Button>
            );
          })}
        </div>
      </FormSection>

      <FormSection title="Teslimat Modu">
        <div className="flex flex-wrap gap-2">
          {Object.entries(notificationDeliveryModeLabels).map(([key, label]) => (
            <Button
              key={key}
              type="button"
              size="sm"
              variant={deliveryMode === Number(key) ? "default" : "outline"}
              onClick={() => setDeliveryMode(Number(key) as NotificationDeliveryMode)}
            >
              {label}
            </Button>
          ))}
        </div>
      </FormSection>

      <FormSection title="Çalışma Günleri">
        <div className="flex flex-wrap gap-2">
          {workingDayOptions.map((day) => (
            <Button
              key={day.bit}
              type="button"
              size="sm"
              variant={workingDaysBitmask & day.bit ? "default" : "outline"}
              onClick={() => toggleDay(day.bit)}
            >
              {day.label}
            </Button>
          ))}
        </div>
      </FormSection>

      <FormSection title="Öncelik Kuralları">
        <Label>Anında teslimat için minimum öncelik</Label>
        <div className="flex flex-wrap gap-2">
          {Object.entries(notificationPriorityLabels).map(([key, label]) => (
            <Button
              key={key}
              type="button"
              size="sm"
              variant={minPriority === Number(key) ? "default" : "outline"}
              onClick={() => setMinPriority(Number(key) as NotificationPriority)}
            >
              {label}
            </Button>
          ))}
        </div>
      </FormSection>
    </FormLayout>
  );
}

export default function NotificationPreferencesPage() {
  const { data, isLoading, isError, refetch } = useNotificationPreferences();

  if (isLoading) return <PageSkeleton />;
  if (isError || !data) {
    return (
      <ErrorState title="Tercihler yüklenemedi" onRetry={() => void refetch()} />
    );
  }

  return (
    <ListLayout
      title="Bildirim Tercihleri"
      description="Kanallar, çalışma günleri ve teslimat modu"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Bildirimler", href: "/notifications" },
        { label: "Tercihler" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/notifications">Merkez</Link>
          </Button>
        </PageActions>
      }
    >
      <NotificationPreferencesForm
        key={`${data.deliveryMode}-${data.workingDaysBitmask}-${data.enabledChannels.join(",")}`}
        data={data}
      />
    </ListLayout>
  );
}
