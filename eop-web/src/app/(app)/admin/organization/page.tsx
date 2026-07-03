"use client";

import { ChevronDown, ChevronRight, Plus, Trash2 } from "lucide-react";
import { useState } from "react";

import { AdminPagination } from "@/components/admin/admin-pagination";
import { PermissionButton } from "@/components/auth/permission-button";
import { ListLayout } from "@/components/layout/list-layout";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { ConfirmDialog } from "@/components/ui/confirm-dialog";
import { DashboardWidget } from "@/components/ui/dashboard-widget";
import { DataTable } from "@/components/ui/data-table";
import {
  Drawer,
  DrawerBody,
  DrawerContent,
  DrawerDescription,
  DrawerFooter,
  DrawerHeader,
  DrawerTitle,
} from "@/components/ui/drawer";
import { EmptyState } from "@/components/ui/empty-state";
import { ErrorState } from "@/components/ui/error-state";
import { FieldMessage } from "@/components/ui/field-message";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { PageSkeleton } from "@/components/ui/page-skeleton";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import {
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Textarea } from "@/components/ui/textarea";
import { useToast } from "@/components/ui/toast";
import {
  useAdminBranches,
  useAdminBusinessUnits,
  useAdminCompanies,
  useAdminDepartments,
  useAdminOrganizationTree,
  useAdminPositions,
  useAdminTeams,
  useCreateAdminBranch,
  useCreateAdminBusinessUnit,
  useCreateAdminCompany,
  useCreateAdminDepartment,
  useCreateAdminPosition,
  useCreateAdminTeam,
  useDeleteAdminBranch,
  useDeleteAdminBusinessUnit,
  useDeleteAdminCompany,
  useDeleteAdminDepartment,
  useDeleteAdminPosition,
  useDeleteAdminTeam,
} from "@/hooks/use-admin";
import { organizationStatusLabels } from "@/lib/admin-labels";
import { ApiError } from "@/lib/api/client";
import { PERMISSIONS } from "@/lib/auth/permissions";
import type { OrganizationTreeNode } from "@/types/admin";

type EntityTab =
  | "business-unit"
  | "company"
  | "branch"
  | "department"
  | "team"
  | "position";

const entityTabLabels: Record<EntityTab, string> = {
  "business-unit": "İş Birimi",
  company: "Şirket",
  branch: "Şube",
  department: "Departman",
  team: "Takım",
  position: "Pozisyon",
};

export default function AdminOrganizationPage() {
  const { toast } = useToast();
  const { data: tree, isLoading, isError, error, refetch } = useAdminOrganizationTree();

  const [listPage, setListPage] = useState(1);
  const [listTab, setListTab] = useState<EntityTab>("business-unit");
  const [viewTab, setViewTab] = useState<"tree" | "list">("tree");

  const { data: businessUnits, isLoading: buLoading } = useAdminBusinessUnits(listPage);
  const { data: companies } = useAdminCompanies(listPage);
  const { data: branches } = useAdminBranches(listPage);
  const { data: departments } = useAdminDepartments(listPage);
  const { data: teams } = useAdminTeams(listPage);
  const { data: positions } = useAdminPositions(listPage);

  const createBU = useCreateAdminBusinessUnit();
  const createCompany = useCreateAdminCompany();
  const createBranch = useCreateAdminBranch();
  const createDepartment = useCreateAdminDepartment();
  const createTeam = useCreateAdminTeam();
  const createPosition = useCreateAdminPosition();

  const deleteBU = useDeleteAdminBusinessUnit();
  const deleteCompany = useDeleteAdminCompany();
  const deleteBranch = useDeleteAdminBranch();
  const deleteDepartment = useDeleteAdminDepartment();
  const deleteTeam = useDeleteAdminTeam();
  const deletePosition = useDeleteAdminPosition();

  const [drawerOpen, setDrawerOpen] = useState(false);
  const [activeTab, setActiveTab] = useState<EntityTab>("business-unit");
  const [formError, setFormError] = useState<string | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<{ tab: EntityTab; id: string; name: string } | null>(
    null,
  );

  const [buName, setBuName] = useState("");
  const [buCode, setBuCode] = useState("");

  const [companyName, setCompanyName] = useState("");
  const [companyCode, setCompanyCode] = useState("");
  const [companyBuId, setCompanyBuId] = useState("");

  const [branchCompanyId, setBranchCompanyId] = useState("");
  const [branchName, setBranchName] = useState("");
  const [branchCode, setBranchCode] = useState("");
  const [branchAddress, setBranchAddress] = useState("");

  const [deptBranchId, setDeptBranchId] = useState("");
  const [deptName, setDeptName] = useState("");
  const [deptCode, setDeptCode] = useState("");

  const [teamDeptId, setTeamDeptId] = useState("");
  const [teamName, setTeamName] = useState("");
  const [teamCode, setTeamCode] = useState("");

  const [positionTitle, setPositionTitle] = useState("");
  const [positionCode, setPositionCode] = useState("");
  const [positionDeptId, setPositionDeptId] = useState("");

  const { data: allBusinessUnits } = useAdminBusinessUnits(1);
  const { data: allCompanies } = useAdminCompanies(1);
  const { data: allBranches } = useAdminBranches(1);
  const { data: allDepartments } = useAdminDepartments(1);

  function openDrawer(tab: EntityTab) {
    setActiveTab(tab);
    setFormError(null);
    setDrawerOpen(true);
  }

  async function handleCreate() {
    setFormError(null);
    try {
      switch (activeTab) {
        case "business-unit":
          await createBU.mutateAsync({ name: buName, code: buCode });
          setBuName("");
          setBuCode("");
          break;
        case "company":
          await createCompany.mutateAsync({
            name: companyName,
            code: companyCode,
            businessUnitId: companyBuId || null,
          });
          setCompanyName("");
          setCompanyCode("");
          setCompanyBuId("");
          break;
        case "branch":
          await createBranch.mutateAsync({
            companyId: branchCompanyId,
            name: branchName,
            code: branchCode,
            address: branchAddress || null,
          });
          setBranchName("");
          setBranchCode("");
          setBranchAddress("");
          break;
        case "department":
          await createDepartment.mutateAsync({
            branchId: deptBranchId,
            name: deptName,
            code: deptCode,
          });
          setDeptName("");
          setDeptCode("");
          break;
        case "team":
          await createTeam.mutateAsync({
            departmentId: teamDeptId,
            name: teamName,
            code: teamCode,
          });
          setTeamName("");
          setTeamCode("");
          break;
        case "position":
          await createPosition.mutateAsync({
            title: positionTitle,
            code: positionCode,
            departmentId: positionDeptId || null,
          });
          setPositionTitle("");
          setPositionCode("");
          setPositionDeptId("");
          break;
      }
      toast({ title: `${entityTabLabels[activeTab]} oluşturuldu`, tone: "success" });
      setDrawerOpen(false);
    } catch (err) {
      setFormError(err instanceof ApiError ? err.message : "Oluşturma başarısız");
    }
  }

  async function handleDelete() {
    if (!deleteTarget) return;
    const { tab, id } = deleteTarget;
    try {
      switch (tab) {
        case "business-unit":
          await deleteBU.mutateAsync(id);
          break;
        case "company":
          await deleteCompany.mutateAsync(id);
          break;
        case "branch":
          await deleteBranch.mutateAsync(id);
          break;
        case "department":
          await deleteDepartment.mutateAsync(id);
          break;
        case "team":
          await deleteTeam.mutateAsync(id);
          break;
        case "position":
          await deletePosition.mutateAsync(id);
          break;
      }
      toast({ title: `${entityTabLabels[tab]} silindi`, tone: "success" });
      setDeleteTarget(null);
    } catch {
      toast({ title: "Silme başarısız", tone: "danger" });
    }
  }

  const isPending =
    createBU.isPending ||
    createCompany.isPending ||
    createBranch.isPending ||
    createDepartment.isPending ||
    createTeam.isPending ||
    createPosition.isPending;

  const listLoading =
    (listTab === "business-unit" && buLoading) ||
    (listTab === "company" && !companies) ||
    (listTab === "branch" && !branches) ||
    (listTab === "department" && !departments) ||
    (listTab === "team" && !teams) ||
    (listTab === "position" && !positions);

  return (
    <ListLayout
      title="Organizasyon"
      description="İş birimi, şirket, şube, departman, takım ve pozisyon yönetimi"
      breadcrumbs={[
        { label: "Yönetim", href: "/admin" },
        { label: "Organizasyon" },
      ]}
      actions={
        <PermissionButton
          permission={PERMISSIONS.admin.organizationManage}
          onClick={() => openDrawer(viewTab === "tree" ? "business-unit" : listTab)}
        >
          <Plus className="mr-2 h-4 w-4" />
          Yeni Kayıt
        </PermissionButton>
      }
    >
      {isLoading && viewTab === "tree" && <PageSkeleton rows={6} />}
      {isError ? (
        <ErrorState
          message={error instanceof Error ? error.message : "Yükleme hatası"}
          onRetry={() => void refetch()}
        />
      ) : null}

      {!isError ? (
        <Tabs value={viewTab} onValueChange={(v) => setViewTab(v as "tree" | "list")}>
          <TabsList className="mb-6">
            <TabsTrigger value="tree">Ağaç Görünümü</TabsTrigger>
            <TabsTrigger value="list">Kayıt Listesi</TabsTrigger>
          </TabsList>

          <TabsContent value="tree">
            <div className="grid gap-6 lg:grid-cols-3">
              <DashboardWidget title="Organizasyon Ağacı" className="lg:col-span-2">
                {!tree?.roots.length ? (
                  <EmptyState
                    title="Organizasyon boş"
                    description="İlk iş birimini veya şirketi oluşturun."
                  />
                ) : (
                  <div className="space-y-1">
                    {tree.roots.map((node) => (
                      <TreeNode key={node.id} node={node} depth={0} />
                    ))}
                  </div>
                )}
              </DashboardWidget>

              <DashboardWidget title="Hızlı Oluştur">
                <div className="grid gap-2">
                  {(Object.keys(entityTabLabels) as EntityTab[]).map((tab) => (
                    <PermissionButton
                      key={tab}
                      permission={PERMISSIONS.admin.organizationManage}
                      variant="outline"
                      className="justify-start"
                      onClick={() => openDrawer(tab)}
                    >
                      {entityTabLabels[tab]} Ekle
                    </PermissionButton>
                  ))}
                </div>
              </DashboardWidget>
            </div>
          </TabsContent>

          <TabsContent value="list">
            <Tabs
              value={listTab}
              onValueChange={(v) => {
                setListTab(v as EntityTab);
                setListPage(1);
              }}
            >
              <TabsList className="mb-4 flex h-auto flex-wrap gap-1">
                {(Object.keys(entityTabLabels) as EntityTab[]).map((tab) => (
                  <TabsTrigger key={tab} value={tab}>
                    {entityTabLabels[tab]}
                  </TabsTrigger>
                ))}
              </TabsList>

              {listLoading ? <PageSkeleton rows={5} /> : null}

              <TabsContent value="business-unit">
                {!buLoading && businessUnits?.items.length === 0 ? (
                  <EmptyState title="İş birimi yok" />
                ) : null}
                {!buLoading && businessUnits && businessUnits.items.length > 0 ? (
                  <>
                    <EntityTable
                      headers={["Ad", "Kod", "Durum", ""]}
                      rows={businessUnits.items.map((item) => ({
                        id: item.id,
                        name: item.name,
                        cells: [
                          item.name,
                          item.code,
                          <Badge key="s" variant="secondary">
                            {organizationStatusLabels[item.status]}
                          </Badge>,
                        ],
                      }))}
                      onDelete={(id, name) => setDeleteTarget({ tab: "business-unit", id, name })}
                    />
                    <AdminPagination data={businessUnits} onPageChange={setListPage} />
                  </>
                ) : null}
              </TabsContent>

              <TabsContent value="company">
                {!companies?.items.length ? <EmptyState title="Şirket yok" /> : null}
                {companies && companies.items.length > 0 ? (
                  <>
                    <EntityTable
                      headers={["Ad", "Kod", "Durum", ""]}
                      rows={companies.items.map((item) => ({
                        id: item.id,
                        name: item.name,
                        cells: [
                          item.name,
                          item.code,
                          <Badge key="s" variant="secondary">
                            {organizationStatusLabels[item.status]}
                          </Badge>,
                        ],
                      }))}
                      onDelete={(id, name) => setDeleteTarget({ tab: "company", id, name })}
                    />
                    <AdminPagination data={companies} onPageChange={setListPage} />
                  </>
                ) : null}
              </TabsContent>

              <TabsContent value="branch">
                {!branches?.items.length ? <EmptyState title="Şube yok" /> : null}
                {branches && branches.items.length > 0 ? (
                  <>
                    <EntityTable
                      headers={["Ad", "Kod", "Durum", ""]}
                      rows={branches.items.map((item) => ({
                        id: item.id,
                        name: item.name,
                        cells: [
                          item.name,
                          item.code,
                          <Badge key="s" variant="secondary">
                            {organizationStatusLabels[item.status]}
                          </Badge>,
                        ],
                      }))}
                      onDelete={(id, name) => setDeleteTarget({ tab: "branch", id, name })}
                    />
                    <AdminPagination data={branches} onPageChange={setListPage} />
                  </>
                ) : null}
              </TabsContent>

              <TabsContent value="department">
                {!departments?.items.length ? <EmptyState title="Departman yok" /> : null}
                {departments && departments.items.length > 0 ? (
                  <>
                    <EntityTable
                      headers={["Ad", "Kod", "Yol", ""]}
                      rows={departments.items.map((item) => ({
                        id: item.id,
                        name: item.name,
                        cells: [item.name, item.code, item.path],
                      }))}
                      onDelete={(id, name) => setDeleteTarget({ tab: "department", id, name })}
                    />
                    <AdminPagination data={departments} onPageChange={setListPage} />
                  </>
                ) : null}
              </TabsContent>

              <TabsContent value="team">
                {!teams?.items.length ? <EmptyState title="Takım yok" /> : null}
                {teams && teams.items.length > 0 ? (
                  <>
                    <EntityTable
                      headers={["Ad", "Kod", "Durum", ""]}
                      rows={teams.items.map((item) => ({
                        id: item.id,
                        name: item.name,
                        cells: [
                          item.name,
                          item.code,
                          <Badge key="s" variant="secondary">
                            {organizationStatusLabels[item.status]}
                          </Badge>,
                        ],
                      }))}
                      onDelete={(id, name) => setDeleteTarget({ tab: "team", id, name })}
                    />
                    <AdminPagination data={teams} onPageChange={setListPage} />
                  </>
                ) : null}
              </TabsContent>

              <TabsContent value="position">
                {!positions?.items.length ? <EmptyState title="Pozisyon yok" /> : null}
                {positions && positions.items.length > 0 ? (
                  <>
                    <EntityTable
                      headers={["Unvan", "Kod", "Durum", ""]}
                      rows={positions.items.map((item) => ({
                        id: item.id,
                        name: item.title,
                        cells: [
                          item.title,
                          item.code,
                          <Badge key="s" variant="secondary">
                            {organizationStatusLabels[item.status]}
                          </Badge>,
                        ],
                      }))}
                      onDelete={(id, name) => setDeleteTarget({ tab: "position", id, name })}
                    />
                    <AdminPagination data={positions} onPageChange={setListPage} />
                  </>
                ) : null}
              </TabsContent>
            </Tabs>
          </TabsContent>
        </Tabs>
      ) : null}

      <Drawer open={drawerOpen} onOpenChange={setDrawerOpen}>
        <DrawerContent widthClassName="w-[480px] max-w-[92vw]">
          <DrawerHeader>
            <DrawerTitle>Yeni {entityTabLabels[activeTab]}</DrawerTitle>
            <DrawerDescription>Organizasyon yapısına yeni bir kayıt ekleyin.</DrawerDescription>
          </DrawerHeader>
          <DrawerBody>
            <Tabs value={activeTab} onValueChange={(v) => setActiveTab(v as EntityTab)}>
              <TabsList className="mb-4 grid w-full grid-cols-3">
                <TabsTrigger value="business-unit">İş Birimi</TabsTrigger>
                <TabsTrigger value="company">Şirket</TabsTrigger>
                <TabsTrigger value="branch">Şube</TabsTrigger>
                <TabsTrigger value="department">Departman</TabsTrigger>
                <TabsTrigger value="team">Takım</TabsTrigger>
                <TabsTrigger value="position">Pozisyon</TabsTrigger>
              </TabsList>

              {formError ? <FieldMessage tone="error">{formError}</FieldMessage> : null}

              <TabsContent value="business-unit" className="grid gap-4">
                <div className="space-y-2">
                  <Label htmlFor="buName">Ad</Label>
                  <Input id="buName" value={buName} onChange={(e) => setBuName(e.target.value)} />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="buCode">Kod</Label>
                  <Input id="buCode" value={buCode} onChange={(e) => setBuCode(e.target.value)} />
                </div>
              </TabsContent>

              <TabsContent value="company" className="grid gap-4">
                <div className="space-y-2">
                  <Label htmlFor="companyName">Ad</Label>
                  <Input id="companyName" value={companyName} onChange={(e) => setCompanyName(e.target.value)} />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="companyCode">Kod</Label>
                  <Input id="companyCode" value={companyCode} onChange={(e) => setCompanyCode(e.target.value)} />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="companyBu">İş Birimi</Label>
                  <Select value={companyBuId || "__none__"} onValueChange={(v) => setCompanyBuId(v === "__none__" ? "" : v)}>
                    <SelectTrigger id="companyBu">
                      <SelectValue placeholder="Seçin" />
                    </SelectTrigger>
                    <SelectContent>
                      <SelectItem value="__none__">Yok</SelectItem>
                      {allBusinessUnits?.items.map((bu) => (
                        <SelectItem key={bu.id} value={bu.id}>
                          {bu.name}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>
              </TabsContent>

              <TabsContent value="branch" className="grid gap-4">
                <div className="space-y-2">
                  <Label htmlFor="branchCompany">Şirket</Label>
                  <Select value={branchCompanyId} onValueChange={setBranchCompanyId}>
                    <SelectTrigger id="branchCompany">
                      <SelectValue placeholder="Şirket seçin" />
                    </SelectTrigger>
                    <SelectContent>
                      {allCompanies?.items.map((c) => (
                        <SelectItem key={c.id} value={c.id}>
                          {c.name}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>
                <div className="space-y-2">
                  <Label htmlFor="branchName">Ad</Label>
                  <Input id="branchName" value={branchName} onChange={(e) => setBranchName(e.target.value)} />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="branchCode">Kod</Label>
                  <Input id="branchCode" value={branchCode} onChange={(e) => setBranchCode(e.target.value)} />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="branchAddress">Adres</Label>
                  <Textarea id="branchAddress" value={branchAddress} onChange={(e) => setBranchAddress(e.target.value)} rows={2} />
                </div>
              </TabsContent>

              <TabsContent value="department" className="grid gap-4">
                <div className="space-y-2">
                  <Label htmlFor="deptBranch">Şube</Label>
                  <Select value={deptBranchId} onValueChange={setDeptBranchId}>
                    <SelectTrigger id="deptBranch">
                      <SelectValue placeholder="Şube seçin" />
                    </SelectTrigger>
                    <SelectContent>
                      {allBranches?.items.map((b) => (
                        <SelectItem key={b.id} value={b.id}>
                          {b.name}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>
                <div className="space-y-2">
                  <Label htmlFor="deptName">Ad</Label>
                  <Input id="deptName" value={deptName} onChange={(e) => setDeptName(e.target.value)} />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="deptCode">Kod</Label>
                  <Input id="deptCode" value={deptCode} onChange={(e) => setDeptCode(e.target.value)} />
                </div>
              </TabsContent>

              <TabsContent value="team" className="grid gap-4">
                <div className="space-y-2">
                  <Label htmlFor="teamDept">Departman</Label>
                  <Select value={teamDeptId} onValueChange={setTeamDeptId}>
                    <SelectTrigger id="teamDept">
                      <SelectValue placeholder="Departman seçin" />
                    </SelectTrigger>
                    <SelectContent>
                      {allDepartments?.items.map((d) => (
                        <SelectItem key={d.id} value={d.id}>
                          {d.name}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>
                <div className="space-y-2">
                  <Label htmlFor="teamName">Ad</Label>
                  <Input id="teamName" value={teamName} onChange={(e) => setTeamName(e.target.value)} />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="teamCode">Kod</Label>
                  <Input id="teamCode" value={teamCode} onChange={(e) => setTeamCode(e.target.value)} />
                </div>
              </TabsContent>

              <TabsContent value="position" className="grid gap-4">
                <div className="space-y-2">
                  <Label htmlFor="positionTitle">Unvan</Label>
                  <Input id="positionTitle" value={positionTitle} onChange={(e) => setPositionTitle(e.target.value)} />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="positionCode">Kod</Label>
                  <Input id="positionCode" value={positionCode} onChange={(e) => setPositionCode(e.target.value)} />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="positionDept">Departman</Label>
                  <Select value={positionDeptId || "__none__"} onValueChange={(v) => setPositionDeptId(v === "__none__" ? "" : v)}>
                    <SelectTrigger id="positionDept">
                      <SelectValue placeholder="Opsiyonel" />
                    </SelectTrigger>
                    <SelectContent>
                      <SelectItem value="__none__">Yok</SelectItem>
                      {allDepartments?.items.map((d) => (
                        <SelectItem key={d.id} value={d.id}>
                          {d.name}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>
              </TabsContent>
            </Tabs>
          </DrawerBody>
          <DrawerFooter className="flex gap-2">
            <Button variant="outline" onClick={() => setDrawerOpen(false)}>
              İptal
            </Button>
            <Button disabled={isPending} onClick={() => void handleCreate()}>
              Oluştur
            </Button>
          </DrawerFooter>
        </DrawerContent>
      </Drawer>

      <ConfirmDialog
        open={Boolean(deleteTarget)}
        onOpenChange={(o) => !o && setDeleteTarget(null)}
        title={`${deleteTarget ? entityTabLabels[deleteTarget.tab] : ""} Sil`}
        description={`"${deleteTarget?.name}" kalıcı olarak silinecek.`}
        confirmLabel="Sil"
        confirmVariant="destructive"
        onConfirm={() => void handleDelete()}
      />
    </ListLayout>
  );
}

function EntityTable({
  headers,
  rows,
  onDelete,
}: {
  headers: string[];
  rows: { id: string; name: string; cells: React.ReactNode[] }[];
  onDelete: (id: string, name: string) => void;
}) {
  return (
    <DataTable>
      <TableHeader>
        <TableRow>
          {headers.map((h) => (
            <TableHead key={h}>{h}</TableHead>
          ))}
        </TableRow>
      </TableHeader>
      <TableBody>
        {rows.map((row) => (
          <TableRow key={row.id}>
            {row.cells.map((cell, i) => (
              <TableCell key={i} className={i === 0 ? "font-medium" : undefined}>
                {cell}
              </TableCell>
            ))}
            <TableCell>
              <PermissionButton
                permission={PERMISSIONS.admin.organizationManage}
                variant="ghost"
                size="sm"
                onClick={() => onDelete(row.id, row.name)}
              >
                <Trash2 className="h-4 w-4 text-destructive" />
              </PermissionButton>
            </TableCell>
          </TableRow>
        ))}
      </TableBody>
    </DataTable>
  );
}

function TreeNode({ node, depth }: { node: OrganizationTreeNode; depth: number }) {
  const [expanded, setExpanded] = useState(depth < 2);
  const hasChildren = node.children.length > 0;

  return (
    <div>
      <button
        type="button"
        className="flex w-full items-center gap-2 rounded-md px-2 py-1.5 text-left text-sm hover:bg-muted/50"
        style={{ paddingLeft: `${depth * 16 + 8}px` }}
        onClick={() => hasChildren && setExpanded((v) => !v)}
      >
        {hasChildren ? (
          expanded ? (
            <ChevronDown className="h-4 w-4 shrink-0 text-muted-foreground" />
          ) : (
            <ChevronRight className="h-4 w-4 shrink-0 text-muted-foreground" />
          )
        ) : (
          <span className="w-4 shrink-0" />
        )}
        <span className="font-medium">{node.name}</span>
        <span className="text-xs text-muted-foreground">{node.code}</span>
        <span className="ml-auto text-xs text-muted-foreground">{node.type}</span>
      </button>
      {expanded && hasChildren ? (
        <div>
          {node.children.map((child) => (
            <TreeNode key={child.id} node={child} depth={depth + 1} />
          ))}
        </div>
      ) : null}
    </div>
  );
}
