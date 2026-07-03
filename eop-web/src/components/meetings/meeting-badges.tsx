import { Badge } from "@/components/ui/badge";
import {
  meetingFormatLabels,
  meetingPriorityLabels,
  meetingStatusLabels,
  priorityBadgeVariant,
  statusBadgeVariant,
} from "@/lib/meeting-labels";
import type { MeetingFormat, MeetingPriority, MeetingStatus } from "@/types/meetings";

type MeetingStatusBadgeProps = {
  status: MeetingStatus;
};

export function MeetingStatusBadge({ status }: MeetingStatusBadgeProps) {
  return (
    <Badge variant={statusBadgeVariant(status)}>
      {meetingStatusLabels[status]}
    </Badge>
  );
}

type MeetingPriorityBadgeProps = {
  priority: MeetingPriority;
};

export function MeetingPriorityBadge({ priority }: MeetingPriorityBadgeProps) {
  return (
    <Badge variant={priorityBadgeVariant(priority)}>
      {meetingPriorityLabels[priority]}
    </Badge>
  );
}

type MeetingFormatBadgeProps = {
  format: MeetingFormat;
};

export function MeetingFormatBadge({ format }: MeetingFormatBadgeProps) {
  return <Badge variant="outline">{meetingFormatLabels[format]}</Badge>;
}
