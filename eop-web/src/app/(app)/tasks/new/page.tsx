"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { useState } from "react";

import { DetailLayout } from "@/components/layout/detail-layout";
import { FormLayout, FormSection } from "@/components/layout/form-layout";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { useTaskMutations } from "@/hooks/use-tasks";
import { taskPriorityLabels, taskSourceLabels } from "@/lib/task-labels";
import { fromDateTimeLocalValue } from "@/lib/date";
import { useAuthStore } from "@/stores/auth-store";
import { WorkTaskPriority, WorkTaskSource } from "@/types/tasks";

export default function NewTaskPage() {
  const router = useRouter();
  const userId = useAuthStore((s) => s.userId);
  const mutations = useTaskMutations();

  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [priority, setPriority] = useState<WorkTaskPriority>(WorkTaskPriority.Medium);
  const [source, setSource] = useState<WorkTaskSource>(WorkTaskSource.Manual);
  const [dueDate, setDueDate] = useState("");

  const create = async () => {
    const id = await mutations.create.mutateAsync({
      title,
      description: description || undefined,
      priority,
      source,
      responsibleUserId: userId ?? undefined,
      dueDate: dueDate ? fromDateTimeLocalValue(dueDate) : undefined,
    });
    router.push(`/tasks/${id}`);
  };

  return (
    <DetailLayout
      title="Yeni Görev"
      description="Manuel görev oluştur"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Görevler", href: "/tasks" },
        { label: "Yeni Görev" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/tasks">Geri</Link>
          </Button>
        </PageActions>
      }
    >
      <FormLayout
        actions={
          <>
            <Button variant="outline" asChild>
              <Link href="/tasks">İptal</Link>
            </Button>
            <Button
              onClick={() => void create()}
              disabled={mutations.create.isPending || !title.trim()}
            >
              Oluştur
            </Button>
          </>
        }
      >
        <FormSection title="Detaylar">
          <div className="space-y-2">
            <Label htmlFor="title">Başlık</Label>
            <Input id="title" value={title} onChange={(e) => setTitle(e.target.value)} />
          </div>
          <div className="space-y-2">
            <Label htmlFor="description">Açıklama</Label>
            <Textarea
              id="description"
              value={description}
              onChange={(e) => setDescription(e.target.value)}
            />
          </div>
          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-2">
              <Label htmlFor="priority">Öncelik</Label>
              <select
                id="priority"
                className="h-9 w-full rounded-md border bg-background px-3 text-sm"
                value={priority}
                onChange={(e) => setPriority(Number(e.target.value) as WorkTaskPriority)}
              >
                {Object.entries(taskPriorityLabels).map(([k, label]) => (
                  <option key={k} value={k}>
                    {label}
                  </option>
                ))}
              </select>
            </div>
            <div className="space-y-2">
              <Label htmlFor="source">Kaynak</Label>
              <select
                id="source"
                className="h-9 w-full rounded-md border bg-background px-3 text-sm"
                value={source}
                onChange={(e) => setSource(Number(e.target.value) as WorkTaskSource)}
              >
                {Object.entries(taskSourceLabels).map(([k, label]) => (
                  <option key={k} value={k}>
                    {label}
                  </option>
                ))}
              </select>
            </div>
          </div>
          <div className="space-y-2">
            <Label htmlFor="dueDate">Bitiş Tarihi</Label>
            <Input
              id="dueDate"
              type="datetime-local"
              value={dueDate}
              onChange={(e) => setDueDate(e.target.value)}
            />
          </div>
        </FormSection>
      </FormLayout>
    </DetailLayout>
  );
}
