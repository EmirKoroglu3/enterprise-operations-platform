import { create } from "zustand";

type WorkflowExecutionUiState = {
  selectedStepId: string | null;
  showRawJson: boolean;
  setSelectedStep: (stepId: string | null) => void;
  toggleRawJson: () => void;
  clear: () => void;
};

export const useWorkflowExecutionStore = create<WorkflowExecutionUiState>((set) => ({
  selectedStepId: null,
  showRawJson: false,
  setSelectedStep: (stepId) => set({ selectedStepId: stepId }),
  toggleRawJson: () => set((s) => ({ showRawJson: !s.showRawJson })),
  clear: () => set({ selectedStepId: null, showRawJson: false }),
}));

