"use client";

import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { useEffect, useState } from "react";

import { ListLayout } from "@/components/layout/list-layout";
import { ErrorState } from "@/components/ui/error-state";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import { completeMicrosoftConnection } from "@/lib/api/microsoft";
import { ApiError } from "@/lib/api/client";

export default function MicrosoftCallbackPage() {
  const searchParams = useSearchParams();
  const router = useRouter();
  const [completionError, setCompletionError] = useState<string | null>(null);

  const code = searchParams.get("code");
  const state = searchParams.get("state");
  const oauthError = searchParams.get("error");

  useEffect(() => {
    if (oauthError || !code || !state || completionError) {
      return;
    }

    void completeMicrosoftConnection(code, state)
      .then(() => {
        router.replace("/microsoft/connections");
      })
      .catch((err) => {
        setCompletionError(
          err instanceof ApiError ? err.message : "Bağlantı tamamlanamadı.",
        );
      });
  }, [code, completionError, oauthError, router, state]);

  if (oauthError) {
    return (
      <CallbackErrorLayout message={oauthError} />
    );
  }

  if (!code || !state) {
    return <CallbackErrorLayout message="Microsoft OAuth yanıtı eksik." />;
  }

  if (completionError) {
    return <CallbackErrorLayout message={completionError} />;
  }

  return <PageSkeleton rows={4} />;
}

function CallbackErrorLayout({ message }: { message: string }) {
  return (
    <ListLayout
      title="Microsoft Bağlantısı"
      description="OAuth geri dönüşü"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Microsoft 365", href: "/microsoft" },
        { label: "Bağlantı" },
      ]}
    >
      <ErrorState title="Bağlantı başarısız" message={message} />
      <div className="mt-4 text-center">
        <Link href="/microsoft/connections" className="text-sm text-primary underline">
          Bağlantılar sayfasına dön
        </Link>
      </div>
    </ListLayout>
  );
}
