"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useCallback, useEffect } from "react";

import {
  advanceWorkflowSimulation,
  getDesignerCanvas,
  getDesignerLibrary,
  getDesignerSnapshots,
  getDesignerTemplates,
  getWorkflowSimulation,
  saveDesignerCanvas,
  startWorkflowSimulation,
  validateDesignerCanvas,
} from "@/lib/api/workflow-designer";
import { useWorkflowDesignerStore } from "@/stores/workflow-designer-store";

export function useDesignerCanvas(workflowVersionId?: string) {
  const setCanvas = useWorkflowDesignerStore((s) => s.setCanvas);
  const query = useQuery({
    queryKey: ["workflow-designer-canvas", workflowVersionId],
    queryFn: () => getDesignerCanvas(workflowVersionId!),
    enabled: Boolean(workflowVersionId),
  });

  useEffect(() => {
    if (query.data) setCanvas(query.data);
  }, [query.data, setCanvas]);

  return query;
}

export function useSaveDesignerCanvas(workflowVersionId: string) {
  const qc = useQueryClient();
  const canvas = useWorkflowDesignerStore((s) => s.canvas);
  const viewport = useWorkflowDesignerStore((s) => s.viewport);
  const markSaved = useWorkflowDesignerStore((s) => s.markSaved);

  return useMutation({
    mutationFn: (opts?: { isAutoSave?: boolean; changeSummary?: string }) =>
      saveDesignerCanvas(workflowVersionId, {
        nodes: canvas?.nodes ?? [],
        edges: canvas?.edges ?? [],
        viewport,
        isAutoSave: opts?.isAutoSave,
        changeSummary: opts?.changeSummary,
      }),
    onSuccess: (data) => {
      markSaved();
      qc.setQueryData(["workflow-designer-canvas", workflowVersionId], data);
    },
  });
}

export function useValidateDesigner(workflowVersionId?: string) {
  return useQuery({
    queryKey: ["workflow-designer-validate", workflowVersionId],
    queryFn: () => validateDesignerCanvas(workflowVersionId!),
    enabled: false,
  });
}

export function useDesignerSnapshots(workflowVersionId?: string) {
  return useQuery({
    queryKey: ["workflow-designer-snapshots", workflowVersionId],
    queryFn: () => getDesignerSnapshots(workflowVersionId!),
    enabled: Boolean(workflowVersionId),
  });
}

export function useDesignerTemplates(scope?: string) {
  return useQuery({
    queryKey: ["workflow-designer-templates", scope],
    queryFn: () => getDesignerTemplates(scope),
  });
}

export function useDesignerLibrary() {
  return useQuery({
    queryKey: ["workflow-designer-library"],
    queryFn: getDesignerLibrary,
  });
}

export function useWorkflowSimulation(sessionId?: string) {
  return useQuery({
    queryKey: ["workflow-simulation", sessionId],
    queryFn: () => getWorkflowSimulation(sessionId!),
    enabled: Boolean(sessionId),
    refetchInterval: (q) => (q.state.data?.status === "Running" ? 2000 : false),
  });
}

export function useStartSimulation() {
  return useMutation({
    mutationFn: (workflowVersionId: string) => startWorkflowSimulation(workflowVersionId),
  });
}

export function useAdvanceSimulation() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (sessionId: string) => advanceWorkflowSimulation(sessionId),
    onSuccess: (data) => qc.setQueryData(["workflow-simulation", data.id], data),
  });
}

export function useDesignerKeyboardShortcuts(workflowVersionId: string, onSave: () => void) {
  const undo = useWorkflowDesignerStore((s) => s.undo);
  const redo = useWorkflowDesignerStore((s) => s.redo);
  const copySelection = useWorkflowDesignerStore((s) => s.copySelection);
  const pasteClipboard = useWorkflowDesignerStore((s) => s.pasteClipboard);

  const handler = useCallback(
    (e: KeyboardEvent) => {
      const mod = e.ctrlKey || e.metaKey;
      if (mod && e.key === "z" && !e.shiftKey) {
        e.preventDefault();
        undo();
      } else if (mod && (e.key === "y" || (e.key === "z" && e.shiftKey))) {
        e.preventDefault();
        redo();
      } else if (mod && e.key === "c") {
        copySelection();
      } else if (mod && e.key === "v") {
        e.preventDefault();
        pasteClipboard();
      } else if (mod && e.key === "s") {
        e.preventDefault();
        onSave();
      }
    },
    [undo, redo, copySelection, pasteClipboard, onSave],
  );

  useEffect(() => {
    window.addEventListener("keydown", handler);
    return () => window.removeEventListener("keydown", handler);
  }, [handler]);
}
