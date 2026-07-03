import { create } from "zustand";

type TaskBoardState = {
  draggingTaskId: string | null;
  sourceColumnId: string | null;
  targetColumnId: string | null;
  isDragging: boolean;
  startDrag: (taskId: string, columnId: string | null) => void;
  setTargetColumn: (columnId: string | null) => void;
  endDrag: () => void;
  clear: () => void;
};

export const useTaskBoardStore = create<TaskBoardState>((set) => ({
  draggingTaskId: null,
  sourceColumnId: null,
  targetColumnId: null,
  isDragging: false,
  startDrag: (taskId, columnId) =>
    set({
      draggingTaskId: taskId,
      sourceColumnId: columnId,
      targetColumnId: columnId,
      isDragging: true,
    }),
  setTargetColumn: (columnId) => set({ targetColumnId: columnId }),
  endDrag: () =>
    set({
      draggingTaskId: null,
      sourceColumnId: null,
      targetColumnId: null,
      isDragging: false,
    }),
  clear: () =>
    set({
      draggingTaskId: null,
      sourceColumnId: null,
      targetColumnId: null,
      isDragging: false,
    }),
}));
