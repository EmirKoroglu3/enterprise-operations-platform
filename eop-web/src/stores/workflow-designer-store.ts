import { create } from "zustand";
import type { WorkflowDesignerCanvas, WorkflowDesignerEdge, WorkflowDesignerNode } from "@/types/workflow-designer";

type DesignerSnapshot = {
  nodes: WorkflowDesignerNode[];
  edges: WorkflowDesignerEdge[];
};

type WorkflowDesignerState = {
  canvas: WorkflowDesignerCanvas | null;
  selectedNodeIds: string[];
  past: DesignerSnapshot[];
  future: DesignerSnapshot[];
  clipboard: DesignerSnapshot | null;
  viewport: { x: number; y: number; zoom: number };
  isDirty: boolean;
  setCanvas: (canvas: WorkflowDesignerCanvas) => void;
  setNodes: (nodes: WorkflowDesignerNode[]) => void;
  setEdges: (edges: WorkflowDesignerEdge[]) => void;
  setSelectedNodeIds: (ids: string[]) => void;
  setViewport: (viewport: { x: number; y: number; zoom: number }) => void;
  pushHistory: () => void;
  undo: () => void;
  redo: () => void;
  copySelection: () => void;
  pasteClipboard: () => void;
  markSaved: () => void;
};

function snapshotFrom(state: WorkflowDesignerState): DesignerSnapshot {
  return {
    nodes: state.canvas?.nodes ?? [],
    edges: state.canvas?.edges ?? [],
  };
}

export const useWorkflowDesignerStore = create<WorkflowDesignerState>((set, get) => ({
  canvas: null,
  selectedNodeIds: [],
  past: [],
  future: [],
  clipboard: null,
  viewport: { x: 0, y: 0, zoom: 1 },
  isDirty: false,
  setCanvas: (canvas) => set({ canvas, isDirty: false, past: [], future: [] }),
  setNodes: (nodes) =>
    set((s) => ({
      canvas: s.canvas ? { ...s.canvas, nodes } : null,
      isDirty: true,
    })),
  setEdges: (edges) =>
    set((s) => ({
      canvas: s.canvas ? { ...s.canvas, edges } : null,
      isDirty: true,
    })),
  setSelectedNodeIds: (ids) => set({ selectedNodeIds: ids }),
  setViewport: (viewport) => set({ viewport }),
  pushHistory: () => {
    const snap = snapshotFrom(get());
    set((s) => ({ past: [...s.past, snap].slice(-50), future: [] }));
  },
  undo: () => {
    const { past, future, canvas } = get();
    if (!canvas || past.length === 0) return;
    const previous = past[past.length - 1];
    const current = snapshotFrom(get());
    set({
      past: past.slice(0, -1),
      future: [current, ...future],
      canvas: { ...canvas, nodes: previous.nodes, edges: previous.edges },
      isDirty: true,
    });
  },
  redo: () => {
    const { future, past, canvas } = get();
    if (!canvas || future.length === 0) return;
    const next = future[0];
    const current = snapshotFrom(get());
    set({
      future: future.slice(1),
      past: [...past, current],
      canvas: { ...canvas, nodes: next.nodes, edges: next.edges },
      isDirty: true,
    });
  },
  copySelection: () => {
    const { canvas, selectedNodeIds } = get();
    if (!canvas || selectedNodeIds.length === 0) return;
    const nodes = canvas.nodes.filter((n) => selectedNodeIds.includes(n.id));
    const nodeIdSet = new Set(nodes.map((n) => n.id));
    const edges = canvas.edges.filter(
      (e) => nodeIdSet.has(e.sourceNodeId) && nodeIdSet.has(e.targetNodeId),
    );
    set({ clipboard: { nodes, edges } });
  },
  pasteClipboard: () => {
    const { clipboard, canvas } = get();
    if (!clipboard || !canvas) return;
    get().pushHistory();
    const offset = 40;
    const idMap = new Map<string, string>();
    const newNodes = clipboard.nodes.map((n) => {
      const newId = crypto.randomUUID();
      idMap.set(n.id, newId);
      return {
        ...n,
        id: newId,
        designerNodeId: newId,
        positionX: n.positionX + offset,
        positionY: n.positionY + offset,
      };
    });
    const newEdges = clipboard.edges.map((e) => ({
      ...e,
      id: crypto.randomUUID(),
      designerEdgeId: crypto.randomUUID(),
      sourceNodeId: idMap.get(e.sourceNodeId) ?? e.sourceNodeId,
      targetNodeId: idMap.get(e.targetNodeId) ?? e.targetNodeId,
    }));
    set({
      canvas: {
        ...canvas,
        nodes: [...canvas.nodes, ...newNodes],
        edges: [...canvas.edges, ...newEdges],
      },
      isDirty: true,
    });
  },
  markSaved: () => set({ isDirty: false }),
}));
