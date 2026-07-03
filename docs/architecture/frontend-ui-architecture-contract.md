# Frontend UI Architecture Contract (ZORUNLU)

**Durum:** Mandatory / Proje standardı (Faz 16)  
**Amaç:** Tüm sayfaların tek bir Fluent 2 / Linear / GitHub yoğunluk çizgisinde, **yalnızca reusable bileşenlerle** compose edilmesi.

---

## 1) Temel Kurallar

- **Sayfa-özel UI yok**: `page.tsx` dosyaları sadece sayfayı compose eder; yeni “tasarım”/layout üretmez.
- **Tek kaynak bileşenler**: Başlık, toolbar, filter bar, kart, tablo, dialog, form section vb. yalnızca `src/components/**` altında tanımlı reusable parçalarla yapılır.
- **Yeni UI ihtiyacı** varsa: önce component library’ye eklenir, sonra sayfada kullanılır.
- **Yükleme / hata / boş durum** standardı: `PageSkeleton`, `ErrorState`, `EmptyState` kullanılır.
- **Spacing / elevation**: `rounded-xl`, `elevation-*`, `glass-panel`, token’lar `globals.css` ile.

---

## 2) Layout Katmanı (Zorunlu)

### 2.1 App layout
- `AppShell` (`src/components/layout/app-shell.tsx`) uygulama kabuğudur.
- `app/(app)/layout.tsx` sadece `AuthGuard` + `AppShell` sarmalar.

### 2.2 List pages
Zorunlu bileşen zinciri:
- `ListLayout`
- `PageHeader` + `Breadcrumbs`
- (Opsiyonel) `Toolbar`
- (Opsiyonel) `FilterBar` + `SearchInput`
- `TableToolbar`
- `DataTable` **veya** `EntityCard` listesi
- (Opsiyonel) `BulkActionsBar`
- `EmptyState` / `ErrorState` / `PageSkeleton`

### 2.3 Detail pages
Zorunlu bileşen zinciri:
- `DetailLayout`
- `PageHeader` + `Breadcrumbs`
- `DashboardWidget` blokları
- `Timeline` ve/veya `ActivityFeed`
- Dialog/confirm: `Modal` / `ConfirmDialog`
- Side UI: `Drawer` (SidePanel kullanımının standardı)

### 2.4 Forms
Zorunlu bileşen zinciri:
- `DetailLayout`
- `FormLayout`
- `FormSection`
- `FormActions`
- Alan validasyonu: `FieldMessage`
- Confirm: `ConfirmDialog`
- Modal/Drawer: `Modal` / `Drawer`

### 2.5 Dashboards
Zorunlu bileşen zinciri:
- `DashboardLayout`
- `DashboardWidget`
- `MetricsGrid` + `StatCard`
- `QuickActions`
- `ActivityFeed`

---

## 3) Navigation (Zorunlu)

- **Başlık**: `PageHeader` (sayfa içinde custom `<h1>` blokları yazılmaz)
- **Breadcrumbs**: `Breadcrumbs` (AppShell otomatik üretir, sayfada override gerekirse `breadcrumbs` prop)
- **Actions**:
  - Header action container: `PageActions`
  - Row actions: `ActionMenu` + `DropdownMenuItem` vb.
- **SidePanel/Drawer**: `Drawer`

---

## 4) Data Display Standardı

- **Tablolar**: `DataTable` + `Table` primitive’leri
- **Kart listeleri**: `EntityCard`
- **KPI**: `MetricsGrid` + `StatCard`
- **Widget**: `DashboardWidget`
- **Status**: `StatusChip` (Badge yerine yoğun status kullanımları için)
- **Timeline/Feed**: `Timeline`, `ActivityFeed`

---

## 5) Forms Standardı

- Form bölümleri: `FormSection`
- Form bottom bar: `FormActions` (sayfada sticky bar yazılmaz)
- Alan mesajı/validasyon: `FieldMessage`
- Confirm: `ConfirmDialog`
- Modal: `Modal`
- Drawer: `Drawer`

---

## 6) Feedback Standardı

- Loading: `PageSkeleton` (veya gerekiyorsa module-specific skeleton bileşenleri)
- Error: `ErrorState` (+ retry)
- Empty: `EmptyState`
- Toast: `useToast()` / `ToastProvider`
- Progress: `Progress`

---

## 7) Dosya/klasör sözleşmeleri

- Reusable UI **mutlaka** `eop-web/src/components/ui/**` veya `eop-web/src/components/layout/**` altında olur.
- `page.tsx` içinde:
  - **Yasak**: yeni layout sınıflarıyla header/toolbars/tables üretmek
  - **Serbest**: component’leri birleştirmek, veri fetch etmek, state yönetmek

---

## 8) Kabul Kriterleri

Bir sayfanın “migrate edilmiş” sayılması için:
- `PageHeader`/`ListLayout`/`DetailLayout`/`DashboardLayout` kullanır
- Old style header block yok
- `EmptyState`/`ErrorState`/`PageSkeleton` kullanır
- Table varsa `DataTable` wrapper kullanır
- Row actions varsa `ActionMenu` kullanır
- Form bottom action bar `FormActions` ile

