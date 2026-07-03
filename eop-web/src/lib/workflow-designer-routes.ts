import type { WorkflowDefinitionDetail } from "@/types/workflows";
import { WorkflowLifecycleState } from "@/types/workflows";

export function resolveDesignerVersionId(
  workflow?: WorkflowDefinitionDetail | null,
  explicitVersionId?: string | null,
): string | undefined {
  if (explicitVersionId) {
    return explicitVersionId;
  }

  const versions = workflow?.versions ?? [];
  const draft = versions.find((v) => v.state === WorkflowLifecycleState.Draft);
  if (draft) {
    return draft.id;
  }

  const latest = [...versions].sort((a, b) => b.versionNumber - a.versionNumber)[0];
  return latest?.id;
}

export function buildDesignerHref(workflowId?: string, versionId?: string): string {
  const params = new URLSearchParams();
  if (versionId) {
    params.set("versionId", versionId);
  }
  if (workflowId) {
    params.set("workflowId", workflowId);
  }
  const query = params.toString();
  return query ? `/workflows/designer?${query}` : "/workflows/designer";
}
