"use client";

import { ChevronDown, ChevronRight, GripVertical } from "lucide-react";
import { useState } from "react";

import { cn } from "@/lib/utils";
import type { OrganizationTreeNode } from "@/types/admin";

type OrganizationTreeViewProps = {
  roots: OrganizationTreeNode[];
  selectedId?: string;
  onSelect?: (node: OrganizationTreeNode) => void;
  className?: string;
};

function TreeNode({
  node,
  depth,
  selectedId,
  onSelect,
}: {
  node: OrganizationTreeNode;
  depth: number;
  selectedId?: string;
  onSelect?: (node: OrganizationTreeNode) => void;
}) {
  const [expanded, setExpanded] = useState(depth < 2);
  const hasChildren = node.children.length > 0;
  const selected = selectedId === node.id;

  return (
    <div role="treeitem" aria-expanded={hasChildren ? expanded : undefined} aria-selected={selected}>
      <div
        className={cn(
          "flex items-center gap-1 rounded-md py-1 pr-2 text-sm",
          selected && "bg-primary/10 text-primary",
        )}
        style={{ paddingLeft: depth * 16 + 4 }}
      >
        <span className="text-muted-foreground" aria-hidden>
          <GripVertical className="h-3.5 w-3.5 opacity-40" />
        </span>
        {hasChildren ? (
          <button
            type="button"
            className="rounded p-0.5 hover:bg-muted"
            aria-label={expanded ? "Daralt" : "Genişlet"}
            onClick={() => setExpanded((e) => !e)}
          >
            {expanded ? <ChevronDown className="h-4 w-4" /> : <ChevronRight className="h-4 w-4" />}
          </button>
        ) : (
          <span className="w-5" />
        )}
        <button
          type="button"
          className="min-w-0 flex-1 truncate text-left hover:underline"
          onClick={() => onSelect?.(node)}
        >
          <span className="font-medium">{node.name}</span>
          <span className="ml-2 text-xs text-muted-foreground">
            {node.type} · {node.code}
          </span>
        </button>
      </div>
      {hasChildren && expanded
        ? node.children.map((child) => (
            <TreeNode
              key={child.id}
              node={child}
              depth={depth + 1}
              selectedId={selectedId}
              onSelect={onSelect}
            />
          ))
        : null}
    </div>
  );
}

export function OrganizationTreeView({
  roots,
  selectedId,
  onSelect,
  className,
}: OrganizationTreeViewProps) {
  if (roots.length === 0) {
    return <p className="text-sm text-muted-foreground">Organizasyon ağacı boş.</p>;
  }

  return (
    <div role="tree" aria-label="Organizasyon hiyerarşisi" className={cn("space-y-0.5", className)}>
      {roots.map((root) => (
        <TreeNode key={root.id} node={root} depth={0} selectedId={selectedId} onSelect={onSelect} />
      ))}
    </div>
  );
}
