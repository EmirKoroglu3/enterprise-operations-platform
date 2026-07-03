# Faz 16 — Legacy Migration Report (Checklist)

**Amaç:** Sayfaları migrate ETMEDEN önce, mevcut frontend’deki legacy/duplicated UI kalıplarını tespit edip checklist üretmek.  
**Not:** Bu rapor, `docs/architecture/frontend-ui-architecture-contract.md` ve `docs/architecture/frontend-ui-architecture-rules.md` ile birlikte **zorunlu** referanstır.

---

## Özet (Tespit edilen legacy kalıplar)

### A) Legacy Header / Layout Blokları
Aşağıdaki sayfalarda hala “old header block” (manuel `<h1 className="text-2xl font-bold tracking-tight">` + flex header layout) kalıbı var:

- `eop-web/src/app/(app)/tasks/my/page.tsx`
- `eop-web/src/app/(app)/documents/[id]/page.tsx`
- `eop-web/src/app/(app)/decisions/new/page.tsx`
- `eop-web/src/app/(app)/meetings/[id]/edit/page.tsx`
- `eop-web/src/app/(app)/decisions/[id]/page.tsx`
- `eop-web/src/app/(app)/documents/shared/page.tsx`
- `eop-web/src/app/(app)/documents/upload/page.tsx`
- `eop-web/src/app/(app)/tasks/new/page.tsx`
- `eop-web/src/app/(app)/tasks/calendar/page.tsx`
- `eop-web/src/app/(app)/meetings/new/page.tsx`
- `eop-web/src/app/(app)/tasks/dashboard/page.tsx`
- `eop-web/src/app/(app)/notifications/templates/page.tsx`
- `eop-web/src/app/(app)/documents/dashboard/page.tsx`
- `eop-web/src/app/(app)/jobs/retry-queue/page.tsx`
- `eop-web/src/app/(app)/meetings/[id]/discussions/page.tsx`
- `eop-web/src/app/(app)/meetings/[id]/minutes/page.tsx`
- `eop-web/src/app/(app)/notifications/inbox/page.tsx`
- `eop-web/src/app/(app)/tasks/board/page.tsx`
- `eop-web/src/app/(app)/jobs/failed/page.tsx`
- `eop-web/src/app/(app)/decisions/dashboard/page.tsx`
- `eop-web/src/app/(app)/meetings/[id]/timeline/page.tsx`
- `eop-web/src/app/(app)/tasks/department/page.tsx`
- `eop-web/src/app/(app)/jobs/scheduler/page.tsx`
- `eop-web/src/app/(app)/meetings/[id]/agenda/page.tsx`
- `eop-web/src/app/(app)/meetings/[id]/live/page.tsx`
- `eop-web/src/app/(app)/jobs/page.tsx`

**Migration hedefi:** Bu sayfalar `ListLayout` / `DetailLayout` / `DashboardLayout` + `PageHeader` kullanacak şekilde güncellenecek.

---

### B) Raw Card-based Sayfa Şablonu
Çok sayıda sayfa hala sayfa-özel olarak `<Card>` bloklarıyla grid ve toolbar üretiyor.

Örnek sayfalar:
- `eop-web/src/app/(app)/search/dashboard/page.tsx` (inline Card blokları)
- `eop-web/src/app/(app)/microsoft/dashboard/page.tsx` (inline Card blokları)
- `eop-web/src/app/(app)/tasks/dashboard/page.tsx` (çok sayıda Card)
- `eop-web/src/app/(app)/documents/dashboard/page.tsx` (dashboard kartları)
- `eop-web/src/app/(app)/jobs/*` (dashboard + table)

**Migration hedefi:** `DashboardLayout` + `MetricsGrid` + `StatCard` + `DashboardWidget` + `QuickActions` standardına taşınacak.

---

### C) Page-specific Tables / Toolbars
Page’lerde doğrudan `Table` primitive ve/veya sayfa-özel filter bar/search bar yapıları var.

Tespit:
- `eop-web/src/app/(app)/meetings/page.tsx` (`<Table>` kullanımı)
- `eop-web/src/app/(app)/documents/[id]/page.tsx` (`<Table>` kullanımı)
- `eop-web/src/app/(app)/notifications/templates/page.tsx` (`<Table>` kullanımı)
- `eop-web/src/app/(app)/jobs/retry-queue/page.tsx` (`<Table>` kullanımı)
- `eop-web/src/app/(app)/jobs/failed/page.tsx` (`<Table>` kullanımı)
- `eop-web/src/app/(app)/jobs/scheduler/page.tsx` (`<Table>` kullanımı)
- `eop-web/src/app/(app)/documents/library/page.tsx` (`<Table>` kullanımı)

**Migration hedefi:** `TableToolbar` + `DataTable` wrapper zorunlu.

---

### D) Login
- `eop-web/src/app/login/page.tsx` yeni token’ları kullanıyor ama “contract standard form layout” (DetailLayout + FormLayout + FormSection + FormActions + FieldMessage) henüz uygulanmadı.

**Migration hedefi:** Login form standardize edilecek (component system only).

---

## Migration Checklist (Uygulama Sırası)

### 1) Layout dönüşümü (global)
- [ ] Tüm list sayfaları `ListLayout` ile compose
- [ ] Tüm detail sayfaları `DetailLayout` ile compose
- [ ] Tüm dashboard sayfaları `DashboardLayout` ile compose
- [ ] Tüm formlar `FormLayout` + `FormSection` + `FormActions` ile

### 2) Header/Actions standardizasyonu
- [ ] Manuel `<h1 ...>` blokları kaldır
- [ ] Header actions `PageActions` üzerinden
- [ ] Row actions `ActionMenu` üzerinden

### 3) Tables standardizasyonu
- [ ] `DataTable` wrapper zorunlu
- [ ] Filtre/search alanları `TableToolbar` + `SearchInput`/`FilterBar`
- [ ] Bulk seçim varsa `BulkActionsBar`

### 4) Feedback standardizasyonu
- [ ] `PageSkeleton` loading
- [ ] `ErrorState` + retry
- [ ] `EmptyState`
- [ ] `useToast()` ile başarı/hata bildirimleri

---

## Notlar / Teknik Borç

- Bu rapor sadece hızlı pattern taramasıyla çıkarıldı; migration sırasında sayfa bazında ek legacy/duplication noktaları da temizlenecek.
- UI Architecture Contract devreye alındı: `.cursor/rules/frontend-ui-architecture.mdc`

