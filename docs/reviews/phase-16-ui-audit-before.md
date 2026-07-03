# Faz 16 — UI/UX Audit (ÖNCE)

**Tarih:** 29 Haziran 2026  
**Kapsam:** Platform Refactoring Sprint — mevcut modüller, yeni iş modülü yok  
**Hedef kalite:** Microsoft 365, Linear, Notion, Jira, GitHub seviyesi enterprise UX

---

## Özet

| Metrik | Değer |
|--------|-------|
| Toplam route | 58 |
| Kritik (P0) bulgu | 1 |
| Yüksek (P1) bulgu | 8 |
| Orta (P2) bulgu | 14 |
| Düşük (P3) bulgu | 12 |
| `loading.tsx` / `error.tsx` | 0 (app grubu) |
| Backend test | 120/120 geçti |
| Frontend build | Başarılı (uyarı yok) |

---

## P0 — Kritik (Kırık Entegrasyonlar)

### 1. Workflow API tam uyumsuzluğu
**Dosya:** `eop-web/src/lib/api/workflows.ts`

Frontend backend ile farklı endpoint sözleşmesi kullanıyordu:

| Frontend (eski) | Backend (gerçek) |
|-----------------|------------------|
| `/api/workflows/templates` | `/api/workflows/catalog/templates` |
| `/api/workflows/executions/{id}` | `/api/workflows/instances/{id}` |
| `/api/workflows/approvals/{id}/approve` | `/api/workflows/instances/{instanceId}/approvals/{approvalRequestId}/approve` |
| `versions/{number}` | `versions/{workflowVersionId}` (GUID) |
| `archiveWorkflow` | `activate` / `deactivate` / `delete` |
| Paginated approval queue | `GET approvals/queue` → düz dizi |

**Etki:** İş akışı listesi, detay, onay kuyruğu ve çalıştırma sayfaları runtime'da 404/400 hatası.

---

## P1 — Yüksek Öncelik

| # | Alan | Sorun |
|---|------|-------|
| 1 | Route boundaries | `(app)` altında `loading.tsx` / `error.tsx` yok |
| 2 | Hub sayfaları | Çoğunda `isError` state ve retry yok |
| 3 | Empty states | Düz metin (`Henüz yok`) — tutarsız, düşük kalite |
| 4 | App shell | Düz sidebar, gruplama yok, breadcrumb yok |
| 5 | Tasarım sistemi | Token/elevation/typography scale yok |
| 6 | Ana sayfa | `/` → `/meetings` (dashboard yerine) |
| 7 | Workflow detay | Olmayan `tags`, `state`, `key` alanları |
| 8 | Onay API | `approverUserId` gönderilmiyordu |

---

## P2 — Orta Öncelik

| # | Alan | Sorun |
|---|------|-------|
| 1 | `getAuthHeaders` kopyaları | `documents.ts`, `search.ts`, `microsoft.ts`, `analytics.ts` |
| 2 | Microsoft modülü | Teams/Outlook stub sayfaları |
| 3 | Kartlar | `shadow-sm` only — premium elevation yok |
| 4 | Renk paleti | Generic shadcn slate — enterprise mavi yok |
| 5 | Spacing | Sayfa başlıkları tutarsız (`text-2xl` vs `text-3xl`) |
| 6 | Skeleton | Shimmer animasyonu yok |
| 7 | Hamburger | `aria-label` eksik (mobil menü aç) |
| 8 | Workflow executions | `neighbor` endpoint yok — önceki/sonraki kırık |
| 9 | Büyük bileşenler | `meeting-form.tsx` ~457 satır, `jobs/page.tsx` ~443 |
| 10 | Performans | Code splitting / lazy load sınırlı |
| 11 | Breadcrumb | Manuel, otomatik route mapping yok |
| 12 | Dashboard hub | Modül hub layout pattern yok |
| 13 | Form validasyon | Birçok formda client-side validation eksik |
| 14 | Responsive | Ultrawide'da içerik max-width sınırı yok |

---

## P3 — Düşük Öncelik

- Duplicate badge/label helpers modüller arası
- `workflow-execution-store` neighbor UI state artığı
- Login sayfası premium redesign bekliyor
- Chart/widget stilleri modüller arası farklı
- Dark mode tokenları tanımlı ama toggle yok
- Tablo bileşenlerinde sticky header eksik
- Filter bar pattern her sayfada farklı implementasyon

---

## Modül Bazlı İnceleme

### İş Akışları (`/workflows/**`)
- **Durum:** Kırık (P0 API)
- Liste, detay, onay, execution sayfaları backend'e bağlanamıyordu
- Designer (`workflow-designer.ts`) ayrı ve doğru — etkilenmedi

### Arama (`/search/**`)
- API entegrasyonu sağlam
- Hub layout ve empty state iyileştirme gerekli

### Toplantılar (`/meetings/**`)
- CRUD çalışıyor
- Form boyutu ve loading state tutarsız

### Görevler, Kararlar, Belgeler, Jobs
- Temel CRUD OK
- Error/empty state standardizasyonu eksik

### Microsoft 365
- Bağlantı dashboard var; Teams/Outlook placeholder

### Dashboard / Analitik
- Widget sayfaları mevcut; görsel tutarlılık düşük

---

## Erişilebilirlik (a11y)

| Sorun | Konum |
|-------|-------|
| Hamburger `aria-label` eksik | `app-shell.tsx` |
| Form `htmlFor` / `id` eksik | Çok sayfa |
| Error `role="alert"` yok | Hata mesajları |
| Breadcrumb `aria-label` yok | — |

---

## Performans Gözlemleri

- Next.js build: 58 route, Turbopack compile ~16s
- Büyük client component'ler memoization olmadan render
- React Query cache key'leri workflow modülünde tutarsız

---

## Sonraki Adımlar (Faz 16 Uygulama)

1. ✅ Workflow API rewrite
2. ✅ Design system tokens (`globals.css`)
3. ✅ Shared components (`PageHeader`, `EmptyState`, `ErrorState`, `PageSkeleton`)
4. ✅ App shell redesign (gruplu nav, breadcrumb, glass)
5. ✅ Route `loading.tsx` / `error.tsx`
6. ⏳ Hub sayfalarına error/empty pattern yayılımı
7. ⏳ Performans (lazy load, memo)
8. ⏳ AFTER audit raporu

---

*Bu rapor refactoring öncesi baseline olarak kaydedilmiştir.*
