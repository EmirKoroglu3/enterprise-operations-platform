export type WorkflowNodeType =
  | "Start"
  | "End"
  | "Task"
  | "Approval"
  | "Decision"
  | "Notification"
  | "Delay"
  | "Condition"
  | "ParallelBranch"
  | "Merge"
  | "Custom";

export type WorkflowEdgeType = "Default" | "True" | "False" | "ConditionMatched";

export type WorkflowLifecycleState = "Draft" | "Published" | "Archived";

export type WorkflowTemplateScope = "System" | "Tenant" | "Company" | "Department";

export type WorkflowSimulationStatus = "Pending" | "Running" | "Completed" | "Cancelled";

export type WorkflowDesignerNode = {
  id: string;
  designerNodeId: string;
  nodeType: WorkflowNodeType;
  label: string;
  configJson?: string | null;
  positionX: number;
  positionY: number;
  width: number;
  height: number;
};

export type WorkflowDesignerEdge = {
  id: string;
  designerEdgeId: string;
  sourceNodeId: string;
  targetNodeId: string;
  edgeType: WorkflowEdgeType;
  conditionExpression?: string | null;
};

export type WorkflowDesignerCanvas = {
  workflowVersionId: string;
  workflowDefinitionId: string;
  versionNumber: number;
  state: WorkflowLifecycleState;
  schemaVersion: string;
  nodes: WorkflowDesignerNode[];
  edges: WorkflowDesignerEdge[];
  viewport?: { x: number; y: number; zoom: number } | null;
};

export type WorkflowDesignerValidation = {
  isValid: boolean;
  issues: Array<{
    code: string;
    message: string;
    severity: string;
    nodeId?: string | null;
    edgeId?: string | null;
  }>;
};

export type WorkflowDesignerSnapshot = {
  id: string;
  revisionNumber: number;
  isAutoSave: boolean;
  changeSummary?: string | null;
  createdAt: string;
};

export type WorkflowVersionDiff = {
  leftVersionId: string;
  rightVersionId: string;
  nodeChanges: Array<{ changeType: string; entityKind: string; entityId?: string | null; summary?: string | null }>;
  edgeChanges: Array<{ changeType: string; entityKind: string; entityId?: string | null; summary?: string | null }>;
};

export type WorkflowDesignerTemplate = {
  id: string;
  name: string;
  description?: string | null;
  scope: WorkflowTemplateScope;
  categoryId?: string | null;
  companyId?: string | null;
  departmentId?: string | null;
  isSystem: boolean;
  isActive: boolean;
  sourceWorkflowDefinitionId?: string | null;
  createdAt: string;
};

export type WorkflowDesignerLibraryItem = {
  id: string;
  name: string;
  description?: string | null;
  scope: WorkflowTemplateScope;
  categoryName?: string | null;
  isSystem: boolean;
  createdAt: string;
};

export type WorkflowSimulationSession = {
  id: string;
  workflowVersionId: string;
  status: WorkflowSimulationStatus;
  currentStepIndex: number;
  timeline: Array<{
    stepIndex: number;
    nodeId: string;
    nodeType: WorkflowNodeType;
    nodeName: string;
    action: string;
    simulatedAt: string;
  }>;
  startedAt?: string | null;
  completedAt?: string | null;
};
