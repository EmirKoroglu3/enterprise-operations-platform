"use client";

import { useCallback, useEffect, useMemo } from "react";
import {
  Background,
  Controls,
  MiniMap,
  ReactFlow,
  addEdge,
  useEdgesState,
  useNodesState,
  type Connection,
  type Edge,
  type Node,
  type OnSelectionChangeParams,
} from "@xyflow/react";
import "@xyflow/react/dist/style.css";

import { useWorkflowDesignerStore } from "@/stores/workflow-designer-store";
import type { WorkflowDesignerEdge, WorkflowDesignerNode } from "@/types/workflow-designer";

const nodeColors: Record<string, string> = {
  Start: "#22c55e",
  End: "#ef4444",
  Task: "#3b82f6",
  Approval: "#f59e0b",
  Decision: "#8b5cf6",
  Notification: "#06b6d4",
  Delay: "#64748b",
  Condition: "#ec4899",
  ParallelBranch: "#14b8a6",
  Merge: "#6366f1",
  Custom: "#a855f7",
};

function toFlowNodes(nodes: WorkflowDesignerNode[]): Node[] {
  return nodes.map((n) => ({
    id: n.id,
    type: "default",
    position: { x: n.positionX, y: n.positionY },
    data: { label: `${n.nodeType}: ${n.label}` },
    style: {
      width: n.width,
      height: n.height,
      borderColor: nodeColors[n.nodeType] ?? "#94a3b8",
      borderWidth: 2,
      borderRadius: 8,
      fontSize: 12,
    },
  }));
}

function toFlowEdges(edges: WorkflowDesignerEdge[]): Edge[] {
  return edges.map((e) => ({
    id: e.id,
    source: e.sourceNodeId,
    target: e.targetNodeId,
    label: e.edgeType !== "Default" ? e.edgeType : undefined,
  }));
}

function fromFlowNodes(nodes: Node[], original: WorkflowDesignerNode[]): WorkflowDesignerNode[] {
  const map = new Map(original.map((n) => [n.id, n]));
  return nodes.map((n) => {
    const base = map.get(n.id);
    return {
      id: n.id,
      designerNodeId: n.id,
      nodeType: base?.nodeType ?? "Task",
      label: base?.label ?? String(n.data.label ?? "Node"),
      configJson: base?.configJson,
      positionX: n.position.x,
      positionY: n.position.y,
      width: (n.style?.width as number) ?? 180,
      height: (n.style?.height as number) ?? 56,
    };
  });
}

function fromFlowEdges(edges: Edge[], original: WorkflowDesignerEdge[]): WorkflowDesignerEdge[] {
  const map = new Map(original.map((e) => [e.id, e]));
  return edges.map((e) => {
    const base = map.get(e.id);
    return {
      id: e.id,
      designerEdgeId: e.id,
      sourceNodeId: e.source,
      targetNodeId: e.target,
      edgeType: base?.edgeType ?? "Default",
      conditionExpression: base?.conditionExpression,
    };
  });
}

type WorkflowDesignerCanvasProps = {
  onConnect?: (nodes: WorkflowDesignerNode[], edges: WorkflowDesignerEdge[]) => void;
};

export function WorkflowDesignerCanvas({ onConnect }: WorkflowDesignerCanvasProps) {
  const canvas = useWorkflowDesignerStore((s) => s.canvas);
  const setNodesInStore = useWorkflowDesignerStore((s) => s.setNodes);
  const setEdgesInStore = useWorkflowDesignerStore((s) => s.setEdges);
  const setSelectedNodeIds = useWorkflowDesignerStore((s) => s.setSelectedNodeIds);
  const pushHistory = useWorkflowDesignerStore((s) => s.pushHistory);
  const viewport = useWorkflowDesignerStore((s) => s.viewport);
  const setViewport = useWorkflowDesignerStore((s) => s.setViewport);

  const initialNodes = useMemo(() => toFlowNodes(canvas?.nodes ?? []), [canvas?.nodes]);
  const initialEdges = useMemo(() => toFlowEdges(canvas?.edges ?? []), [canvas?.edges]);

  const [nodes, setNodes, onNodesChange] = useNodesState(initialNodes);
  const [edges, setEdges, onEdgesChange] = useEdgesState(initialEdges);

  useEffect(() => {
    setNodes(toFlowNodes(canvas?.nodes ?? []));
    setEdges(toFlowEdges(canvas?.edges ?? []));
  }, [canvas?.workflowVersionId, setNodes, setEdges, canvas?.nodes, canvas?.edges]);

  const syncStore = useCallback(
    (nextNodes: Node[], nextEdges: Edge[]) => {
      if (!canvas) return;
      const mappedNodes = fromFlowNodes(nextNodes, canvas.nodes);
      const mappedEdges = fromFlowEdges(nextEdges, canvas.edges);
      setNodesInStore(mappedNodes);
      setEdgesInStore(mappedEdges);
      onConnect?.(mappedNodes, mappedEdges);
    },
    [canvas, setNodesInStore, setEdgesInStore, onConnect],
  );

  const handleConnect = useCallback(
    (connection: Connection) => {
      pushHistory();
      setEdges((eds) => {
        const next = addEdge(connection, eds);
        syncStore(nodes, next);
        return next;
      });
    },
    [nodes, pushHistory, setEdges, syncStore],
  );

  const handleNodeDragStop = useCallback(() => {
    pushHistory();
    syncStore(nodes, edges);
  }, [nodes, edges, pushHistory, syncStore]);

  const handleSelectionChange = useCallback(
    ({ nodes: selected }: OnSelectionChangeParams) => {
      setSelectedNodeIds(selected.map((n) => n.id));
    },
    [setSelectedNodeIds],
  );

  if (!canvas) {
    return (
      <div className="flex h-full items-center justify-center text-muted-foreground">
        Taslak sürüm seçin veya yükleniyor…
      </div>
    );
  }

  return (
    <div className="h-full w-full rounded-lg border bg-background">
      <ReactFlow
        nodes={nodes}
        edges={edges}
        onNodesChange={onNodesChange}
        onEdgesChange={onEdgesChange}
        onConnect={handleConnect}
        onNodeDragStop={handleNodeDragStop}
        onSelectionChange={handleSelectionChange}
        defaultViewport={viewport}
        onMoveEnd={(_, vp) => setViewport(vp)}
        fitView
        multiSelectionKeyCode="Shift"
        deleteKeyCode={["Backspace", "Delete"]}
        panOnScroll
        selectionOnDrag
      >
        <Background gap={16} />
        <MiniMap pannable zoomable />
        <Controls showInteractive />
      </ReactFlow>
    </div>
  );
}
