import { Button } from "@/components/ui/button";
import type { PaginatedList } from "@/types/admin";

type AdminPaginationProps<T> = {
  data: PaginatedList<T> | undefined;
  onPageChange: (page: number) => void;
};

export function AdminPagination<T>({ data, onPageChange }: AdminPaginationProps<T>) {
  if (!data || data.totalPages <= 1) return null;

  return (
    <div className="flex items-center justify-between gap-4 pt-4">
      <p className="text-sm text-muted-foreground">
        Toplam {data.totalCount} kayıt · Sayfa {data.pageNumber}/{data.totalPages}
      </p>
      <div className="flex gap-2">
        <Button
          variant="outline"
          size="sm"
          disabled={!data.hasPreviousPage}
          onClick={() => onPageChange(data.pageNumber - 1)}
        >
          Önceki
        </Button>
        <Button
          variant="outline"
          size="sm"
          disabled={!data.hasNextPage}
          onClick={() => onPageChange(data.pageNumber + 1)}
        >
          Sonraki
        </Button>
      </div>
    </div>
  );
}
