import { PageLayout } from '../../../components/layout/PageLayout';
import { PageHeader } from '../../../components/layout/PageHeader';
import { DataTable, type DataTableColumn } from '../../../components/page/DataTable';
import { PageCard } from '../../../components/page/PageCard';
import { useStockTransactions } from '../api/operationsQueries';
import type { StockTransaction } from '../api/types';

export function StockMovementsPage() {
  const stock = useStockTransactions();

  const columns: DataTableColumn<StockTransaction>[] = [
    {
      id: 'when',
      label: 'Recorded',
      sortable: true,
      sortValue: (row) => row.recordedAtUtc,
      render: (row) => new Date(row.recordedAtUtc).toLocaleString(),
    },
    {
      id: 'type',
      label: 'Type',
      render: (row) => String(row.transactionType),
    },
    {
      id: 'qty',
      label: 'Quantity',
      sortable: true,
      sortValue: (row) => row.signedQuantity,
      render: (row) => row.signedQuantity,
    },
    {
      id: 'reference',
      label: 'Reference',
      render: (row) => row.reference,
    },
    {
      id: 'reason',
      label: 'Reason',
      render: (row) => row.reason ?? '—',
    },
  ];

  return (
    <PageLayout>
      <PageCard>
        <PageHeader
          title="Stock movements"
          subtitle="Recent stock transactions from the Resources service (read-only)."
        />
        <DataTable
          rows={stock.data?.items ?? []}
          columns={columns}
          getRowId={(row) => row.id}
          loading={stock.isPending}
          error={
            stock.isError
              ? 'Could not load stock movements.'
              : null
          }
          searchPlaceholder="Search reference…"
          searchFilter={(row, q) =>
            row.reference.toLowerCase().includes(q) ||
            (row.reason ?? '').toLowerCase().includes(q)
          }
          emptyTitle="No stock movements"
          emptyDescription="No stock transactions were returned."
        />
      </PageCard>
    </PageLayout>
  );
}
