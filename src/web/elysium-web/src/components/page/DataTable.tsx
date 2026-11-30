import { useMemo, useState, type ReactNode } from 'react';

import {
  Box,
  MenuItem,
  OutlinedInput,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TablePagination,
  TableRow,
  TableSortLabel,
  TextField,
  Typography,
} from '@mui/material';

import { Inbox } from 'lucide-react';

import { LoadingState } from '../feedback/LoadingState';
import { EmptyState } from './EmptyState';
import { themeTokens } from '../../theme/tokens';

export interface DataTableColumn<T> {
  id: string;
  label: string;
  sortable?: boolean;
  align?: 'left' | 'right' | 'center';
  width?: number | string;
  render: (row: T) => ReactNode;
  sortValue?: (row: T) => string | number;
}

interface DataTableProps<T> {
  rows: T[];
  columns: DataTableColumn<T>[];
  getRowId: (row: T) => string;
  loading?: boolean;
  error?: string | null;
  emptyTitle?: string;
  emptyDescription?: string;
  searchPlaceholder?: string;
  searchFilter?: (row: T, query: string) => boolean;
  filterOptions?: { label: string; value: string }[];
  filterValue?: string;
  onFilterChange?: (value: string) => void;
  filterLabel?: string;
  pageSizeOptions?: number[];
}

type SortDir = 'asc' | 'desc';

export function DataTable<T>({
  rows,
  columns,
  getRowId,
  loading = false,
  error = null,
  emptyTitle = 'No records',
  emptyDescription = 'Nothing to show yet.',
  searchPlaceholder = 'Search…',
  searchFilter,
  filterOptions,
  filterValue,
  onFilterChange,
  filterLabel = 'Filter',
  pageSizeOptions = [5, 10, 25],
}: DataTableProps<T>) {
  const [query, setQuery] = useState('');
  const [sortBy, setSortBy] = useState<string | null>(null);
  const [sortDir, setSortDir] = useState<SortDir>('asc');
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(pageSizeOptions[0] ?? 10);

  const filtered = useMemo(() => {
    let next = rows;
    if (searchFilter && query.trim()) {
      const q = query.trim().toLowerCase();
      next = next.filter((row) => searchFilter(row, q));
    }
    if (sortBy) {
      const column = columns.find((c) => c.id === sortBy);
      if (column?.sortValue) {
        next = [...next].sort((a, b) => {
          const av = column.sortValue!(a);
          const bv = column.sortValue!(b);
          if (av < bv) return sortDir === 'asc' ? -1 : 1;
          if (av > bv) return sortDir === 'asc' ? 1 : -1;
          return 0;
        });
      }
    }
    return next;
  }, [rows, query, searchFilter, sortBy, sortDir, columns]);

  const pageRows = filtered.slice(
    page * rowsPerPage,
    page * rowsPerPage + rowsPerPage,
  );

  const toggleSort = (id: string) => {
    if (sortBy === id) {
      setSortDir((d) => (d === 'asc' ? 'desc' : 'asc'));
    } else {
      setSortBy(id);
      setSortDir('asc');
    }
  };

  if (loading) {
    return <LoadingState variant="skeleton" message="Loading…" />;
  }

  if (error) {
    return (
      <Paper
        elevation={0}
        sx={{
          p: 2,
          border: `1px solid var(--danger-border)`,
          borderRadius: themeTokens.radius.card,
          backgroundColor: 'var(--danger-bg)',
        }}
      >
        <Typography color="error">{error}</Typography>
      </Paper>
    );
  }

  return (
    <Box sx={{ minWidth: 0 }}>
      <Box
        sx={{
          display: 'flex',
          flexWrap: 'wrap',
          gap: 1.5,
          mb: 1.5,
        }}
      >
        {searchFilter && (
          <OutlinedInput
            value={query}
            onChange={(e) => {
              setQuery(e.target.value);
              setPage(0);
            }}
            placeholder={searchPlaceholder}
            size="small"
            sx={{ minWidth: 200, flex: '1 1 200px' }}
          />
        )}
        {filterOptions && onFilterChange && (
          <TextField
            select
            size="small"
            label={filterLabel}
            value={filterValue ?? ''}
            onChange={(e) => {
              onFilterChange(e.target.value);
              setPage(0);
            }}
            sx={{ minWidth: 160 }}
          >
            {filterOptions.map((opt) => (
              <MenuItem key={opt.value} value={opt.value}>
                {opt.label}
              </MenuItem>
            ))}
          </TextField>
        )}
      </Box>

      {filtered.length === 0 ? (
        <EmptyState
          icon={<Inbox size={22} strokeWidth={1.75} />}
          title={emptyTitle}
          message={emptyDescription}
        />
      ) : (
        <>
          <TableContainer
            sx={{
              border: `1px solid ${themeTokens.color.line.default}`,
              borderRadius: themeTokens.radius.card,
              overflowX: 'auto',
            }}
          >
            <Table size="small">
              <TableHead>
                <TableRow>
                  {columns.map((column) => (
                    <TableCell
                      key={column.id}
                      align={column.align}
                      sx={{ width: column.width }}
                    >
                      {column.sortable ? (
                        <TableSortLabel
                          active={sortBy === column.id}
                          direction={sortBy === column.id ? sortDir : 'asc'}
                          onClick={() => toggleSort(column.id)}
                        >
                          {column.label}
                        </TableSortLabel>
                      ) : (
                        column.label
                      )}
                    </TableCell>
                  ))}
                </TableRow>
              </TableHead>
              <TableBody>
                {pageRows.map((row) => (
                  <TableRow key={getRowId(row)} hover>
                    {columns.map((column) => (
                      <TableCell key={column.id} align={column.align}>
                        {column.render(row)}
                      </TableCell>
                    ))}
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </TableContainer>
          <TablePagination
            component="div"
            count={filtered.length}
            page={page}
            onPageChange={(_, next) => setPage(next)}
            rowsPerPage={rowsPerPage}
            onRowsPerPageChange={(e) => {
              setRowsPerPage(Number(e.target.value));
              setPage(0);
            }}
            rowsPerPageOptions={pageSizeOptions}
          />
        </>
      )}
    </Box>
  );
}
