"use client";

import { useMemo, useState } from "react";

import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { Textarea } from "@/components/ui/textarea";
import { useMeetingCatalog } from "@/hooks/use-meetings";
import { fromDateTimeLocalValue, toDateTimeLocalValue } from "@/lib/date";
import {
  meetingFormatLabels,
  meetingPriorityLabels,
  meetingScopeLabels,
} from "@/lib/meeting-labels";
import {
  MeetingFormat,
  MeetingPriority,
  MeetingScope,
  type CreateMeetingPayload,
  type MeetingDetail,
  type UpdateMeetingPayload,
} from "@/types/meetings";

export type MeetingFormValues = {
  title: string;
  description: string;
  startAt: string;
  endAt: string;
  timeZone: string;
  format: MeetingFormat;
  scope: MeetingScope;
  priority: MeetingPriority;
  meetingTypeId: string;
  categoryId: string;
  meetingRoomId: string;
  templateId: string;
  capacity: string;
  onlineMeetingUrl: string;
  labelIds: string[];
};

const defaultValues: MeetingFormValues = {
  title: "",
  description: "",
  startAt: toDateTimeLocalValue(new Date().toISOString()),
  endAt: toDateTimeLocalValue(
    new Date(Date.now() + 60 * 60 * 1000).toISOString(),
  ),
  timeZone: Intl.DateTimeFormat().resolvedOptions().timeZone || "UTC",
  format: MeetingFormat.Online,
  scope: MeetingScope.Internal,
  priority: MeetingPriority.Medium,
  meetingTypeId: "",
  categoryId: "",
  meetingRoomId: "",
  templateId: "",
  capacity: "",
  onlineMeetingUrl: "",
  labelIds: [],
};

export function meetingToFormValues(meeting: MeetingDetail): MeetingFormValues {
  return {
    title: meeting.title,
    description: meeting.description ?? "",
    startAt: toDateTimeLocalValue(meeting.startAt),
    endAt: toDateTimeLocalValue(meeting.endAt),
    timeZone: meeting.timeZone,
    format: meeting.format,
    scope: meeting.scope,
    priority: meeting.priority,
    meetingTypeId: meeting.meetingTypeId ?? "",
    categoryId: meeting.categoryId ?? "",
    meetingRoomId: meeting.meetingRoomId ?? "",
    templateId: meeting.templateId ?? "",
    capacity: meeting.capacity?.toString() ?? "",
    onlineMeetingUrl: meeting.onlineMeetingUrl ?? "",
    labelIds: meeting.labelIds ?? [],
  };
}

export function formValuesToCreatePayload(
  values: MeetingFormValues,
): CreateMeetingPayload {
  return {
    title: values.title.trim(),
    description: values.description.trim() || null,
    startAt: fromDateTimeLocalValue(values.startAt),
    endAt: fromDateTimeLocalValue(values.endAt),
    timeZone: values.timeZone,
    format: values.format,
    scope: values.scope,
    priority: values.priority,
    meetingTypeId: values.meetingTypeId || null,
    categoryId: values.categoryId || null,
    templateId: values.templateId || null,
    meetingRoomId: values.meetingRoomId || null,
    capacity: values.capacity ? Number(values.capacity) : null,
    onlineMeetingUrl: values.onlineMeetingUrl.trim() || null,
    labelIds: values.labelIds,
  };
}

export function formValuesToUpdatePayload(
  values: MeetingFormValues,
): UpdateMeetingPayload {
  const create = formValuesToCreatePayload(values);
  return {
    title: create.title,
    startAt: create.startAt,
    endAt: create.endAt,
    description: create.description,
    timeZone: create.timeZone ?? "UTC",
    format: create.format ?? MeetingFormat.Online,
    scope: create.scope ?? MeetingScope.Internal,
    priority: create.priority ?? MeetingPriority.Medium,
    meetingTypeId: create.meetingTypeId,
    categoryId: create.categoryId,
    meetingRoomId: create.meetingRoomId,
    capacity: create.capacity,
    onlineMeetingUrl: create.onlineMeetingUrl,
    departmentId: null,
    companyId: null,
    labelIds: create.labelIds,
  };
}

type MeetingFormProps = {
  initialValues?: MeetingFormValues;
  onSubmit: (values: MeetingFormValues) => Promise<void>;
  submitLabel: string;
  isSubmitting?: boolean;
};

export function MeetingForm({
  initialValues,
  onSubmit,
  submitLabel,
  isSubmitting,
}: MeetingFormProps) {
  const [values, setValues] = useState<MeetingFormValues>(
    initialValues ?? defaultValues,
  );
  const { types, categories, labels, templates, rooms } = useMeetingCatalog();

  const activeLabels = useMemo(
    () => labels.data?.items ?? [],
    [labels.data],
  );

  const toggleLabel = (id: string) => {
    setValues((prev) => ({
      ...prev,
      labelIds: prev.labelIds.includes(id)
        ? prev.labelIds.filter((x) => x !== id)
        : [...prev.labelIds, id],
    }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    await onSubmit(values);
  };

  return (
    <form onSubmit={handleSubmit} className="space-y-6">
      <div className="grid gap-4 md:grid-cols-2">
        <div className="space-y-2 md:col-span-2">
          <Label htmlFor="title">Başlık</Label>
          <Input
            id="title"
            value={values.title}
            onChange={(e) => setValues({ ...values, title: e.target.value })}
            required
            placeholder="Toplantı başlığı"
          />
        </div>

        <div className="space-y-2 md:col-span-2">
          <Label htmlFor="description">Açıklama</Label>
          <Textarea
            id="description"
            value={values.description}
            onChange={(e) =>
              setValues({ ...values, description: e.target.value })
            }
            rows={4}
            placeholder="Toplantı açıklaması"
          />
        </div>

        <div className="space-y-2">
          <Label htmlFor="startAt">Başlangıç</Label>
          <Input
            id="startAt"
            type="datetime-local"
            value={values.startAt}
            onChange={(e) => setValues({ ...values, startAt: e.target.value })}
            required
          />
        </div>

        <div className="space-y-2">
          <Label htmlFor="endAt">Bitiş</Label>
          <Input
            id="endAt"
            type="datetime-local"
            value={values.endAt}
            onChange={(e) => setValues({ ...values, endAt: e.target.value })}
            required
          />
        </div>

        <div className="space-y-2">
          <Label htmlFor="timeZone">Saat Dilimi</Label>
          <Input
            id="timeZone"
            value={values.timeZone}
            onChange={(e) => setValues({ ...values, timeZone: e.target.value })}
            required
          />
        </div>

        <div className="space-y-2">
          <Label>Format</Label>
          <Select
            value={String(values.format)}
            onValueChange={(v) =>
              setValues({ ...values, format: Number(v) as MeetingFormat })
            }
          >
            <SelectTrigger>
              <SelectValue />
            </SelectTrigger>
            <SelectContent>
              {Object.entries(meetingFormatLabels).map(([k, label]) => (
                <SelectItem key={k} value={k}>
                  {label}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        </div>

        <div className="space-y-2">
          <Label>Kapsam</Label>
          <Select
            value={String(values.scope)}
            onValueChange={(v) =>
              setValues({ ...values, scope: Number(v) as MeetingScope })
            }
          >
            <SelectTrigger>
              <SelectValue />
            </SelectTrigger>
            <SelectContent>
              {Object.entries(meetingScopeLabels).map(([k, label]) => (
                <SelectItem key={k} value={k}>
                  {label}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        </div>

        <div className="space-y-2">
          <Label>Öncelik</Label>
          <Select
            value={String(values.priority)}
            onValueChange={(v) =>
              setValues({ ...values, priority: Number(v) as MeetingPriority })
            }
          >
            <SelectTrigger>
              <SelectValue />
            </SelectTrigger>
            <SelectContent>
              {Object.entries(meetingPriorityLabels).map(([k, label]) => (
                <SelectItem key={k} value={k}>
                  {label}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        </div>

        <div className="space-y-2">
          <Label>Toplantı Tipi</Label>
          <Select
            value={values.meetingTypeId || "none"}
            onValueChange={(v) =>
              setValues({
                ...values,
                meetingTypeId: v === "none" ? "" : v,
              })
            }
          >
            <SelectTrigger>
              <SelectValue placeholder="Seçiniz" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="none">Seçilmedi</SelectItem>
              {types.data?.items.map((t) => (
                <SelectItem key={t.id} value={t.id}>
                  {t.name}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        </div>

        <div className="space-y-2">
          <Label>Kategori</Label>
          <Select
            value={values.categoryId || "none"}
            onValueChange={(v) =>
              setValues({
                ...values,
                categoryId: v === "none" ? "" : v,
              })
            }
          >
            <SelectTrigger>
              <SelectValue placeholder="Seçiniz" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="none">Seçilmedi</SelectItem>
              {categories.data?.items.map((c) => (
                <SelectItem key={c.id} value={c.id}>
                  {c.name}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        </div>

        <div className="space-y-2">
          <Label>Şablon</Label>
          <Select
            value={values.templateId || "none"}
            onValueChange={(v) =>
              setValues({
                ...values,
                templateId: v === "none" ? "" : v,
              })
            }
          >
            <SelectTrigger>
              <SelectValue placeholder="Seçiniz" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="none">Seçilmedi</SelectItem>
              {templates.data?.items.map((t) => (
                <SelectItem key={t.id} value={t.id}>
                  {t.name}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        </div>

        <div className="space-y-2">
          <Label>Toplantı Odası</Label>
          <Select
            value={values.meetingRoomId || "none"}
            onValueChange={(v) =>
              setValues({
                ...values,
                meetingRoomId: v === "none" ? "" : v,
              })
            }
          >
            <SelectTrigger>
              <SelectValue placeholder="Seçiniz" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="none">Seçilmedi</SelectItem>
              {rooms.data?.items.map((r) => (
                <SelectItem key={r.id} value={r.id}>
                  {r.name} ({r.capacity})
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        </div>

        <div className="space-y-2">
          <Label htmlFor="capacity">Kapasite</Label>
          <Input
            id="capacity"
            type="number"
            min={1}
            value={values.capacity}
            onChange={(e) => setValues({ ...values, capacity: e.target.value })}
          />
        </div>

        <div className="space-y-2 md:col-span-2">
          <Label htmlFor="onlineMeetingUrl">Çevrimiçi Toplantı URL</Label>
          <Input
            id="onlineMeetingUrl"
            type="url"
            value={values.onlineMeetingUrl}
            onChange={(e) =>
              setValues({ ...values, onlineMeetingUrl: e.target.value })
            }
            placeholder="https://..."
          />
        </div>

        {activeLabels.length > 0 && (
          <div className="space-y-2 md:col-span-2">
            <Label>Etiketler</Label>
            <div className="flex flex-wrap gap-2">
              {activeLabels.map((label) => {
                const selected = values.labelIds.includes(label.id);
                return (
                  <button
                    key={label.id}
                    type="button"
                    onClick={() => toggleLabel(label.id)}
                  >
                    <Badge
                      variant={selected ? "default" : "outline"}
                      style={
                        selected
                          ? { backgroundColor: label.color, borderColor: label.color }
                          : { borderColor: label.color, color: label.color }
                      }
                    >
                      {label.name}
                    </Badge>
                  </button>
                );
              })}
            </div>
          </div>
        )}
      </div>

      <div className="flex justify-end">
        <Button type="submit" disabled={isSubmitting}>
          {isSubmitting ? "Kaydediliyor..." : submitLabel}
        </Button>
      </div>
    </form>
  );
}
