"use client";

import Link from "next/link";
import { useEffect, useState } from "react";

import { ListLayout } from "@/components/layout/list-layout";
import { PageActions } from "@/components/layout/page-actions";
import { TableToolbar } from "@/components/layout/table-toolbar";
import { Button } from "@/components/ui/button";
import { ActivityFeed } from "@/components/ui/activity-feed";
import { EmptyState } from "@/components/ui/empty-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { SearchInput } from "@/components/ui/search-input";
import { StatusChip } from "@/components/ui/status-chip";
import { useDebouncedValue } from "@/hooks/use-debounced-value";
import {
  useNotificationInbox,
  useNotificationMutations,
  notificationKeys,
} from "@/hooks/use-notifications";
import {
  notificationInboxStateLabels,
  notificationPriorityBadgeVariant,
  notificationPriorityLabels,
  notificationSourceModuleLabels,
} from "@/lib/notification-labels";
import { connectNotificationHub, disconnectNotificationHub } from "@/lib/signalr/notification-hub";
import { formatDateTime } from "@/lib/date";
import { useNotificationsStore } from "@/stores/notifications-store";
import { NotificationInboxState } from "@/types/notifications";
import { useQueryClient } from "@tanstack/react-query";

export default function NotificationInboxPage() {
  const [pageNumber, setPageNumber] = useState(1);
  const pageSize = 20;
  const inboxFilter = useNotificationsStore((s) => s.inboxFilter);
  const setInboxFilter = useNotificationsStore((s) => s.setInboxFilter);
  const [keywordInput, setKeywordInput] = useState(inboxFilter.keywords);
  const debouncedKeywords = useDebouncedValue(keywordInput);
  const qc = useQueryClient();

  const { data, isLoading } = useNotificationInbox({
    pageNumber,
    pageSize,
    filter: {
      inboxState: inboxFilter.inboxState,
      keywords: debouncedKeywords || undefined,
      includeSnoozed: inboxFilter.includeSnoozed,
    },
  });
  const mutations = useNotificationMutations();

  useEffect(() => {
    let active = true;
    void connectNotificationHub(() => {
      if (active) void qc.invalidateQueries({ queryKey: notificationKeys.all });
    }).catch(() => undefined);
    return () => {
      active = false;
      void disconnectNotificationHub();
    };
  }, [qc]);

  const initialLoading = isLoading && !data;

  return (
    <ListLayout
      title="Gelen Kutusu"
      description="Bildirimlerinizi yönetin"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Bildirimler", href: "/notifications" },
        { label: "Gelen Kutusu" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/notifications">Merkez</Link>
          </Button>
        </PageActions>
      }
      filters={
        <>
          <SearchInput
            placeholder="Ara…"
            value={keywordInput}
            onChange={(e) => {
              setKeywordInput(e.target.value);
              setInboxFilter({ keywords: e.target.value });
              setPageNumber(1);
            }}
            className="sm:max-w-xs"
          />
          <div className="flex flex-wrap gap-2">
            <Button
              size="sm"
              variant={inboxFilter.inboxState === undefined ? "default" : "outline"}
              onClick={() => {
                setInboxFilter({ inboxState: undefined });
                setPageNumber(1);
              }}
            >
              Tümü
            </Button>
            <Button
              size="sm"
              variant={
                inboxFilter.inboxState === NotificationInboxState.Unread ? "default" : "outline"
              }
              onClick={() => {
                setInboxFilter({ inboxState: NotificationInboxState.Unread });
                setPageNumber(1);
              }}
            >
              Okunmamış
            </Button>
            <Button
              size="sm"
              variant={
                inboxFilter.inboxState === NotificationInboxState.Archived ? "default" : "outline"
              }
              onClick={() => {
                setInboxFilter({ inboxState: NotificationInboxState.Archived });
                setPageNumber(1);
              }}
            >
              Arşiv
            </Button>
          </div>
        </>
      }
    >
      {initialLoading ? (
        <PageSkeleton />
      ) : (
        <>
      <TableToolbar meta={`Toplam: ${data?.totalCount ?? 0}`} />

      {data?.items.length === 0 ? (
        <EmptyState title="Bildirim yok" />
      ) : (
        <ActivityFeed
          items={data!.items.map((item) => ({
            id: item.id,
            title: item.title,
            description: item.summary ?? item.body,
            time: formatDateTime(item.createdAt),
            right: (
              <div className="flex flex-col items-end gap-2">
                <div className="flex flex-wrap justify-end gap-1">
                  {item.isPinned && <StatusChip label="Sabitlendi" tone="neutral" dot={false} />}
                  <StatusChip
                    label={notificationPriorityLabels[item.priority]}
                    tone={
                      notificationPriorityBadgeVariant(item.priority) === "destructive"
                        ? "danger"
                        : notificationPriorityBadgeVariant(item.priority) === "default"
                          ? "info"
                          : "neutral"
                    }
                    dot={false}
                  />
                  <StatusChip
                    label={notificationSourceModuleLabels[item.sourceModule]}
                    tone="neutral"
                    dot={false}
                  />
                  <StatusChip
                    label={notificationInboxStateLabels[item.inboxState]}
                    tone={item.inboxState === NotificationInboxState.Unread ? "info" : "neutral"}
                    dot={false}
                  />
                </div>
                <div className="flex flex-wrap gap-1">
                  {item.inboxState === NotificationInboxState.Unread ? (
                    <Button
                      size="sm"
                      variant="outline"
                      onClick={() => void mutations.markRead.mutateAsync(item.id)}
                    >
                      Okundu
                    </Button>
                  ) : (
                    <Button
                      size="sm"
                      variant="outline"
                      onClick={() => void mutations.markUnread.mutateAsync(item.id)}
                    >
                      Okunmadı
                    </Button>
                  )}
                  <Button
                    size="sm"
                    variant="outline"
                    onClick={() => void mutations.archive.mutateAsync(item.id)}
                  >
                    Arşivle
                  </Button>
                  {item.isPinned ? (
                    <Button
                      size="sm"
                      variant="ghost"
                      onClick={() => void mutations.unpin.mutateAsync(item.id)}
                    >
                      Sabiti Kaldır
                    </Button>
                  ) : (
                    <Button
                      size="sm"
                      variant="ghost"
                      onClick={() => void mutations.pin.mutateAsync(item.id)}
                    >
                      Sabitle
                    </Button>
                  )}
                  <Button
                    size="sm"
                    variant="ghost"
                    onClick={() =>
                      void mutations.snooze.mutateAsync({
                        id: item.id,
                        until: new Date(Date.now() + 3600000).toISOString(),
                      })
                    }
                  >
                    1s Ertele
                  </Button>
                  <Button
                    size="sm"
                    variant="destructive"
                    onClick={() => void mutations.delete.mutateAsync(item.id)}
                  >
                    Sil
                  </Button>
                </div>
              </div>
            ),
          }))}
        />
      )}

      {data && data.totalPages > 1 && (
        <TableToolbar
          right={
            <>
              <Button
                variant="outline"
                size="sm"
                disabled={!data.hasPreviousPage}
                onClick={() => setPageNumber((p) => Math.max(1, p - 1))}
              >
                Önceki
              </Button>
              <span className="text-sm text-muted-foreground">
                {data.pageNumber} / {data.totalPages}
              </span>
              <Button
                variant="outline"
                size="sm"
                disabled={!data.hasNextPage}
                onClick={() => setPageNumber((p) => p + 1)}
              >
                Sonraki
              </Button>
            </>
          }
        />
      )}
        </>
      )}
    </ListLayout>
  );
}
