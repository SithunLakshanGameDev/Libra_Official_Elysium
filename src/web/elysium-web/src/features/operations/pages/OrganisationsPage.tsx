import { PageLayout } from '../../../components/layout/PageLayout';
import { PageHeader } from '../../../components/layout/PageHeader';
import { DataTable, type DataTableColumn } from '../../../components/page/DataTable';
import { PageCard } from '../../../components/page/PageCard';
import { useOrganisations } from '../api/operationsQueries';
import type { OrganisationItem } from '../api/types';

export function OrganisationsPage() {
  const organisations = useOrganisations();

  const columns: DataTableColumn<OrganisationItem>[] = [
    {
      id: 'name',
      label: 'Organisation',
      sortable: true,
      sortValue: (row) => row.name,
      render: (row) => row.name,
    },
    {
      id: 'id',
      label: 'Id',
      render: (row) => row.id,
    },
  ];

  return (
    <PageLayout>
      <PageCard>
        <PageHeader
          title="Organisations"
          subtitle="Organisations from the Identity service."
        />
        <DataTable
          rows={organisations.data?.items ?? []}
          columns={columns}
          getRowId={(row) => row.id}
          loading={organisations.isPending}
          error={
            organisations.isError
              ? 'Could not load organisations.'
              : null
          }
          searchPlaceholder="Search organisations…"
          searchFilter={(row, q) => row.name.toLowerCase().includes(q)}
          emptyTitle="No organisations"
          emptyDescription="No organisations were returned for your account."
        />
      </PageCard>
    </PageLayout>
  );
}
