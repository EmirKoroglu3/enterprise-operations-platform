# Frontend Architecture Rules (ZORUNLU) — Reusable UI Only

Bu doküman, Faz 16 kapsamında frontend için **zorunlu** kurallar setidir.

> Detaylı layout zincirleri için: `docs/architecture/frontend-ui-architecture-contract.md`

---

## 1) Yasaklar (Hard rules)

Yeni veya güncellenen hiçbir `page.tsx` şunları içeremez:

- **Custom page header** blokları (manuel `<h1>`, `<p className="text-muted-foreground">` vb. düzen)
  - Kullanılacak: `PageHeader` / `ListLayout` / `DetailLayout` / `DashboardLayout`
- **Kopya toolbar / filter bar / search bar**
  - Kullanılacak: `Toolbar`, `FilterBar`, `SearchInput`, `TableToolbar`
- **Kopya card/grid tasarımı**
  - Kullanılacak: `EntityCard`, `StatCard`, `DashboardWidget`
- **Kopya table wrapper**
  - Kullanılacak: `DataTable` + `Table` primitive’leri
- **Kopya dialog/confirm**
  - Kullanılacak: `Modal`, `ConfirmDialog`, `Drawer`
- **Kopya form section / sticky footer**
  - Kullanılacak: `FormLayout`, `FormSection`, `FormActions`, `FieldMessage`
- **Page-specific status badge**
  - Kullanılacak: `StatusChip` (veya sınırlı olarak `Badge`)

---

## 2) Zorunlu UI parçaları

Her sayfa şu standard state’leri sunmalıdır:
- Loading: `PageSkeleton`
- Error: `ErrorState` (retry ile)
- Empty: `EmptyState`

Her list sayfası:
- `ListLayout` + `TableToolbar` + (`DataTable` veya `EntityCard`)
- Seçim/bulk varsa: `BulkActionsBar`

Her detail sayfası:
- `DetailLayout`
- İçerik blokları: `DashboardWidget`
- Aktivite: `Timeline` / `ActivityFeed` (uygunsa)

Her form:
- `FormLayout` + `FormSection` + `FormActions`
- Inline validation: `FieldMessage`

---

## 3) Kod organizasyonu

- UI bileşenleri: `src/components/ui/**`, `src/components/layout/**`
- Sayfalar: `src/app/**/page.tsx` (compose + data fetch)
- “Bir defa yaz, her yerde kullan” prensibi: component eklemeden aynı UI’ı yeniden yazmak yasaktır.

---

## 4) İnceleme checklist’i (PR)

PR incelemede şu soruların hepsi “Evet” olmalı:
- Sayfa `ListLayout/DetailLayout/DashboardLayout` kullanıyor mu?
- Header ve actions `PageHeader/PageActions` üzerinden mi?
- Loading/error/empty state standard mı?
- Table varsa `DataTable` kullanıyor mu?
- Dialog/confirm standard mı?
- Form action bar `FormActions` mı?
- Aynı JSX/stil başka sayfada tekrar edilmiş mi?

