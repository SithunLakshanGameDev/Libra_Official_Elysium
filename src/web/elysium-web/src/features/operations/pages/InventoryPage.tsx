import { PageLayout } from '../../../components/layout/PageLayout';
import { PageHeader } from '../../../components/layout/PageHeader';
import { DataTable, type DataTableColumn } from '../../../components/page/DataTable';
import { PageCard } from '../../../components/page/PageCard';
import { StatusBadge } from '../../../components/page/StatusBadge';
import { useInventory } from '../api/operationsQueries';
import type { InventoryBalance } from '../api/types';

export function InventoryPage() {
  const inventory = useInventory();

  const columns: DataTableColumn<InventoryBalance>[] = [
    {
      id: 'item',
      label: 'Resource item',
      render: (row) => row.resourceItemId.slice(0, 8) + '…',
      sortable: true,
      sortValue: (row) => row.resourceItemId,
    },
    {
      id: 'location',
      label: 'Location',
      render: (row) => row.inventoryLocationId.slice(0, 8) + '…',
    },
    {
      id: 'onHand',
      label: 'On hand',
      sortable: true,
      sortValue: (row) => row.quantityOnHand,
      render: (row) => row.quantityOnHand,
    },
    {
      id: 'reserved',
      label: 'Reserved',
      render: (row) => row.quantityReserved,
    },
    {
      id: 'available',
      label: 'Available',
      sortable: true,
      sortValue: (row) => row.availableQuantity,
      render: (row) => (
        <>
          {row.availableQuantity}{' '}
          {row.availableQuantity <= 0 && (
            <StatusBadge label="Low" tone="critical" />
          )}
        </>
      ),
    },
  ];

  return (
    <PageLayout>
      <PageCard>
        <PageHeader
          title="Inventory"
          subtitle="Live balances from the Resources inventory endpoint (read-only)."
        />
        <DataTable
          rows={inventory.data?.items ?? []}
          columns={columns}
          getRowId={(row) =>
            `${row.resourceItemId}-${row.inventoryLocationId}`
          }
          loading={inventory.isPending}
          error={
            inventory.isError
              ? 'Could not load inventory. Sign in with a logistics or coordinator role.'
              : null
          }
          searchPlaceholder="Search by id…"
          searchFilter={(row, q) =>
            row.resourceItemId.toLowerCase().includes(q) ||
            row.inventoryLocationId.toLowerCase().includes(q)
          }
          emptyTitle="No inventory rows"
          emptyDescription="The Resources service returned no stock balances."
        />
      </PageCard>
    </PageLayout>
  );
}
