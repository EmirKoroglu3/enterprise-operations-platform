"use client";

import Link from "next/link";
import { useRef, useState } from "react";

import { FormLayout, FormSection } from "@/components/layout/form-layout";
import { ListLayout } from "@/components/layout/list-layout";
import { PageActions } from "@/components/layout/page-actions";
import { Button } from "@/components/ui/button";
import { FieldMessage } from "@/components/ui/field-message";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { useDocumentMutations } from "@/hooks/use-documents";
import { useDocumentsStore } from "@/stores/documents-store";

export default function UploadCenterPage() {
  const fileRef = useRef<HTMLInputElement>(null);
  const [keywords, setKeywords] = useState("");
  const [description, setDescription] = useState("");
  const folderId = useDocumentsStore((s) => s.currentFolderId);
  const mutations = useDocumentMutations();

  const handleUpload = async () => {
    const file = fileRef.current?.files?.[0];
    if (!file) return;
    await mutations.upload.mutateAsync({
      file,
      folderId,
      keywords: keywords || undefined,
      description: description || undefined,
    });
    if (fileRef.current) fileRef.current.value = "";
    setKeywords("");
    setDescription("");
  };

  return (
    <ListLayout
      title="Yükleme Merkezi"
      description="Yeni belge yükle"
      breadcrumbs={[
        { label: "Ana Sayfa", href: "/dashboard" },
        { label: "Belgeler", href: "/documents" },
        { label: "Yükleme" },
      ]}
      actions={
        <PageActions>
          <Button variant="outline" asChild>
            <Link href="/documents">Merkez</Link>
          </Button>
        </PageActions>
      }
    >
      <FormLayout
        actions={
          <Button onClick={() => void handleUpload()} disabled={mutations.upload.isPending}>
            {mutations.upload.isPending ? "Yükleniyor…" : "Yükle"}
          </Button>
        }
      >
        <FormSection title="Dosya Yükle" description="Belge dosyasını ve metadata bilgilerini girin">
          <div className="space-y-2">
            <Label htmlFor="file">Dosya</Label>
            <Input id="file" type="file" ref={fileRef} />
          </div>
          <div className="space-y-2">
            <Label htmlFor="keywords">Anahtar Kelimeler</Label>
            <Input
              id="keywords"
              value={keywords}
              onChange={(e) => setKeywords(e.target.value)}
              placeholder="virgülle ayırın"
            />
          </div>
          <div className="space-y-2">
            <Label htmlFor="description">Açıklama</Label>
            <Input
              id="description"
              value={description}
              onChange={(e) => setDescription(e.target.value)}
            />
          </div>
          {folderId && <FieldMessage>Hedef klasör seçili</FieldMessage>}
        </FormSection>
      </FormLayout>
    </ListLayout>
  );
}
