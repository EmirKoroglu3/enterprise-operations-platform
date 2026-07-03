"use client";

import { useEffect } from "react";

import { ErrorState } from "@/components/ui/error-state";

export default function AppError({
  error,
  reset,
}: {
  error: Error & { digest?: string };
  reset: () => void;
}) {
  useEffect(() => {
    console.error(error);
  }, [error]);

  return (
    <ErrorState
      title="Sayfa yüklenemedi"
      message={error.message || "Beklenmeyen bir hata oluştu."}
      onRetry={reset}
    />
  );
}
