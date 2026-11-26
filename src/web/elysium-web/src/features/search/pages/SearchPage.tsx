import { useMemo } from 'react';

import { SearchOffRounded } from '@mui/icons-material';
import { Box, Button, Typography } from '@mui/material';
import { Link as RouterLink, useSearchParams } from 'react-router-dom';

import { StatusChip } from '../../../components/page/Badges';
import { EmptyState } from '../../../components/page/EmptyState';
import {
  PageCard,
} from '../../../components/page/PageCard';
import { PageHeader } from '../../../components/layout/PageHeader';
import {
  assistanceDetailsPath,
  newsDetailsPath,
  resourceDetailsPath,
  routePaths,
} from '../../../routes/routePaths';
import { themeTokens } from '../../../theme/tokens';
import { useRequests } from '../../assistance/state/requestsStore';
import { newsArticles } from '../../news/data/newsArticles';
import { resources } from '../../resources/data/resources';

interface SearchHit {
  id: string;
  title: string;
  detail: string;
  to: string;
}

function matches(needle: string, ...parts: string[]) {
  return parts.join(' ').toLowerCase().includes(needle);
}

/**
 * Searches the data this screen already holds (mock today, adapters later).
 * "My requests" is matched only against the signed-in citizen's own requests.
 */
export function SearchPage() {
  const [params] = useSearchParams();
  const term = (params.get('q') ?? '').trim();
  const needle = term.toLowerCase();
  const requests = useRequests();

  const groups = useMemo(() => {
    if (!needle) {
      return [];
    }

    const found: Array<{ key: string; label: string; hits: SearchHit[] }> = [
      {
        key: 'resources',
        label: 'Resources',
        hits: resources
          .filter((r) => matches(needle, r.name, r.type, r.district, r.description))
          .map((r) => ({
            id: r.id,
            title: r.name,
            detail: `${r.type} · ${r.district} District`,
            to: resourceDetailsPath(r.id),
          })),
      },
      {
        key: 'requests',
        label: 'My requests',
        hits: requests
          .filter((r) => matches(needle, r.id, r.title, r.district))
          .map((r) => ({
            id: r.id,
            title: r.title,
            detail: `${r.id} · ${r.district} District`,
            to: assistanceDetailsPath(r.id),
          })),
      },
      {
        key: 'news',
        label: 'News & Updates',
        hits: newsArticles
          .filter((a) => matches(needle, a.title, a.summary, a.affectedArea))
          .map((a) => ({
            id: a.id,
            title: a.title,
            detail: `${a.publishedLabel} · ${a.affectedArea}`,
            to: newsDetailsPath(a.id),
          })),
      },
    ];

    return found.filter((group) => group.hits.length > 0);
  }, [needle, requests]);

  const total = groups.reduce((sum, group) => sum + group.hits.length, 0);

  return (
    <PageCard labelledBy="search-title">
      <PageHeader
        id="search-title"
        title="Search"
        subtitle={
          term
            ? `Results for “${term}”`
            : 'Type in the search box above to look through resources, your requests and news.'
        }
      />

      {term && (
        <Typography
          role="status"
          sx={{ mt: 1.5, color: themeTokens.color.ink[600], fontSize: '0.78rem' }}
        >
          {total === 1 ? '1 result' : `${total} results`}
        </Typography>
      )}

      {term && total === 0 && (
        <EmptyState
          icon={<SearchOffRounded />}
          title="Nothing found"
          message="Check the spelling, try a shorter word, or browse the sections from the menu."
          action={
            <Button component={RouterLink} to={routePaths.resources}>
              Browse resources
            </Button>
          }
        />
      )}

      {groups.map((group) => (
        <Box key={group.key} component="section" aria-label={group.label} sx={{ mt: 2.5 }}>
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
            <Typography
              component="h2"
              sx={{ fontSize: '1rem', fontWeight: 750, color: themeTokens.color.ink[950] }}
            >
              {group.label}
            </Typography>
            <StatusChip tone="slate" label={String(group.hits.length)} />
          </Box>

          <Box component="ul" sx={{ display: 'grid', gap: 1, m: 0, mt: 1, p: 0, listStyle: 'none' }}>
            {group.hits.map((hit) => (
              <Box component="li" key={hit.id}>
                <Box
                  component={RouterLink}
                  to={hit.to}
                  sx={{
                    display: 'block',
                    minHeight: 44,
                    px: 1.75,
                    py: 1.1,
                    borderRadius: '14px',
                    color: 'inherit',
                    textDecoration: 'none',
                    backgroundColor: 'rgba(255,255,255,0.85)',
                    border: `1px solid ${themeTokens.color.line.subtle}`,
                    '&:hover': { boxShadow: themeTokens.shadow.interactive },
                  }}
                >
                  <Typography sx={{ fontSize: '0.92rem', fontWeight: 700, color: themeTokens.color.ink[950] }}>
                    {hit.title}
                  </Typography>
                  <Typography sx={{ fontSize: '0.78rem', color: themeTokens.color.ink[600] }}>
                    {hit.detail}
                  </Typography>
                </Box>
              </Box>
            ))}
          </Box>
        </Box>
      ))}
    </PageCard>
  );
}
