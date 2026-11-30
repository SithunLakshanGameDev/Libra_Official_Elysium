import { useMemo, useState } from 'react';

import { ArrowRight, Search, SearchX } from 'lucide-react';
import {
  Alert,
  Box,
  Button,
  InputAdornment,
  OutlinedInput,
  Typography,
} from '@mui/material';
import { useNavigate, useParams, useSearchParams } from 'react-router-dom';

import { PageLayout } from '../../../components/layout/PageLayout';
import { PageHeader } from '../../../components/layout/PageHeader';
import { StatusChip } from '../../../components/page/Badges';
import { FilterChips } from '../../../components/page/Controls';
import { EmptyState } from '../../../components/page/EmptyState';
import {
  PageCard,
  RailTitle,
} from '../../../components/page/PageCard';
import { useQueryState } from '../../../hooks/useQueryState';
import { newsDetailsPath, routePaths } from '../../../routes/routePaths';
import { themeTokens } from '../../../theme/tokens';
import { ArticleDialog } from '../components/ArticleDialog';
import { NewsCover } from '../components/NewsCover';
import { NewsItemMeta } from '../components/NewsItemMeta';
import { categoryMeta, sourceMeta } from '../components/newsLabels';
import { usePublicAlerts } from '../../assistance/api/emergencyOpsApi';
import { newsArticles } from '../data/newsArticles';
import type { NewsArticle, NewsCategory, SourceClassification } from '../types';

const filters = ['all', 'alert', 'update', 'story', 'elysium'] as const;
type Filter = (typeof filters)[number];

const sourceKeys = Object.keys(sourceMeta) as SourceClassification[];

export function NewsPage() {
  const liveAlerts = usePublicAlerts();
  const [filter, setFilter] = useQueryState<Filter>('type', 'all', filters);
  const [query, setQuery] = useState('');
  const { articleId } = useParams();
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const search = searchParams.toString() ? `?${searchParams.toString()}` : '';

  // The open article lives in the URL (/news/:articleId): linkable, reloadable,
  // and closed by the Back button.
  const openArticle = newsArticles.find((a) => a.id === articleId) ?? null;
  const unavailable = Boolean(articleId) && !openArticle;

  const openItem = (article: NewsArticle) =>
    navigate(`${newsDetailsPath(article.id)}${search}`);
  const closeItem = () => navigate(`${routePaths.news}${search}`);

  const results = useMemo(() => {
    const needle = query.trim().toLowerCase();

    return newsArticles.filter(
      (article) =>
        (filter === 'all' || article.category === filter) &&
        (!needle ||
          `${article.title} ${article.summary} ${article.affectedArea} ${sourceMeta[article.source].label}`
            .toLowerCase()
            .includes(needle)),
    );
  }, [filter, query]);

  const featured = !query && results.length >= 3 ? results[0] : null;
  const rest = featured ? results.slice(1) : results;

  const countFor = (value: Filter) =>
    newsArticles.filter((a) => value === 'all' || a.category === value).length;

  return (
    <PageLayout
      stickyRail
      rail={
        <>
          <PageCard>
            <RailTitle id="labels-title">What the labels mean</RailTitle>

            <Box
              component="ul"
              aria-labelledby="labels-title"
              sx={{ display: 'grid', gap: 1.5, m: 0, mt: 1.5, p: 0, listStyle: 'none' }}
            >
              {(Object.keys(categoryMeta) as NewsCategory[]).map((key) => (
                <Box component="li" key={key} sx={{ display: 'grid', gap: 0.5 }}>
                  <Box>
                    <StatusChip
                      tone={categoryMeta[key].tone}
                      label={categoryMeta[key].label}
                    />
                  </Box>
                  <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.8rem', lineHeight: 1.45 }}>
                    {categoryMeta[key].meaning}
                  </Typography>
                </Box>
              ))}
            </Box>
          </PageCard>

          <PageCard>
            <RailTitle id="sources-title">Where information comes from</RailTitle>

            <Box
              component="ul"
              aria-labelledby="sources-title"
              sx={{ display: 'grid', gap: 1.25, m: 0, mt: 1.5, p: 0, listStyle: 'none' }}
            >
              {sourceKeys.map((key) => (
                <Box component="li" key={key} sx={{ display: 'grid', gap: 0.5 }}>
                  <Box>
                    <StatusChip
                      tone={sourceMeta[key].tone}
                      label={sourceMeta[key].label}
                    />
                  </Box>
                  <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.8rem', lineHeight: 1.45 }}>
                    {sourceMeta[key].meaning}
                  </Typography>
                </Box>
              ))}
            </Box>

            <Typography sx={{ mt: 1.5, color: themeTokens.color.ink[600], fontSize: '0.8rem', lineHeight: 1.5 }}>
              If something looks wrong, trust official instructions first.
            </Typography>
          </PageCard>
        </>
      }
    >
      <PageCard labelledBy="news-title">
        <PageHeader
          id="news-title"
          title="News & Updates"
          subtitle="Verified stories, official announcements and community updates."
        />

        {(liveAlerts.data ?? []).length > 0 && (
          <Box sx={{ mt: 2, display: 'grid', gap: 1 }}>
            <Typography sx={{ fontWeight: 700, fontSize: '0.9rem' }}>
              Live public alerts
            </Typography>
            {liveAlerts.data!.slice(0, 3).map((alert) => (
              <Alert key={alert.id} severity="warning" variant="outlined">
                <Typography sx={{ fontWeight: 700 }}>{alert.title}</Typography>
                <Typography variant="body2">{alert.body}</Typography>
              </Alert>
            ))}
          </Box>
        )}

        {unavailable && (
          <Alert
            severity="info"
            sx={{ mt: 2 }}
            action={
              <Button color="inherit" size="small" onClick={closeItem}>
                Dismiss
              </Button>
            }
          >
            That article is not available. It may have been removed.
          </Alert>
        )}

        <Box
          sx={{
            display: 'flex',
            flexWrap: 'wrap',
            alignItems: 'center',
            justifyContent: 'space-between',
            gap: 1.5,
            mt: 2.5,
          }}
        >
          <FilterChips
            value={filter}
            onChange={setFilter}
            ariaLabel="Filter news by type"
            options={filters.map((value) => ({
              value,
              label: value === 'all' ? 'All' : categoryMeta[value].filterLabel,
              count: countFor(value),
            }))}
          />

          <OutlinedInput
            type="search"
            value={query}
            onChange={(event) => setQuery(event.target.value)}
            placeholder="Search news"
            inputProps={{ 'aria-label': 'Search news' }}
            startAdornment={
              <InputAdornment position="start">
                <Search size={16} strokeWidth={1.75} aria-hidden="true" />
              </InputAdornment>
            }
            sx={{
              width: { xs: '100%', sm: 260 },
              height: 44,
              borderRadius: themeTokens.radius.pill,
              backgroundColor: 'var(--panel-bg)',
              fontSize: '0.86rem',
            }}
          />
        </Box>

        <Typography
          role="status"
          sx={{ mt: 1.5, color: themeTokens.color.ink[600], fontSize: '0.78rem' }}
        >
          {results.length === 1 ? '1 item' : `${results.length} items`}
        </Typography>

        {results.length === 0 ? (
          <EmptyState
            icon={<SearchX size={18} strokeWidth={1.75} />}
            title="No news found"
            message="Try a different word, or show all types of news."
            action={
              <Button
                onClick={() => {
                  setQuery('');
                  setFilter('all');
                }}
              >
                Clear search and filters
              </Button>
            }
          />
        ) : (
          <Box sx={{ display: 'grid', gap: 2, mt: 1.5 }}>
            {featured && (
              <FeaturedCard article={featured} onOpen={() => openItem(featured)} />
            )}

            <Box
              component="ul"
              sx={{
                display: 'grid',
                gridTemplateColumns: 'repeat(auto-fill, minmax(min(100%, 260px), 1fr))',
                gap: 2,
                m: 0,
                p: 0,
                listStyle: 'none',
              }}
            >
              {rest.map((article) => (
                <Box component="li" key={article.id} sx={{ display: 'flex' }}>
                  <ArticleCard article={article} onOpen={() => openItem(article)} />
                </Box>
              ))}
            </Box>
          </Box>
        )}
      </PageCard>

      <ArticleDialog article={openArticle} onClose={closeItem} />
    </PageLayout>
  );
}

/** Critical alerts get a heavier border, a tint and an icon so they stand out without relying on red. */
function cardSurface(article: NewsArticle) {
  const critical = article.category === 'alert' && article.state === 'active';

  return {
    overflow: 'hidden',
    borderRadius: themeTokens.radius.card,
    backgroundColor: critical ? 'var(--danger-bg-strong)' : 'var(--panel-bg)',
    backgroundImage: 'none',
    border: critical
      ? '2px solid var(--critical)'
      : `1px solid ${themeTokens.color.line.subtle}`,
    boxShadow: themeTokens.shadow.surface,
    opacity: article.state === 'withdrawn' ? 0.85 : 1,
  } as const;
}

function ReadMore({ article, onOpen }: { article: NewsArticle; onOpen: () => void }) {
  return (
    <Button
      type="button"
      onClick={onOpen}
      endIcon={<ArrowRight size={16} strokeWidth={1.75} />}
      aria-label={`Read more: ${article.title}`}
      sx={{ minHeight: 44, color: themeTokens.color.focus }}
    >
      Read more
    </Button>
  );
}

function FeaturedCard({ article, onOpen }: { article: NewsArticle; onOpen: () => void }) {
  return (
    <Box
      component="article"
      sx={{
        ...cardSurface(article),
        display: 'grid',
        gridTemplateColumns: { xs: '1fr', md: 'minmax(0, 5fr) minmax(0, 6fr)' },
        boxShadow: themeTokens.shadow.floating,
      }}
    >
      <NewsCover
        scene={article.scene}
        src={article.coverImage}
        alt={article.coverAlt}
        height="100%"
        loading="eager"
      />

      <Box sx={{ display: 'grid', alignContent: 'center', gap: 1.25, p: { xs: 2, md: 3 } }}>
        <NewsItemMeta article={article} />

        <Typography
          component="h2"
          sx={{ color: themeTokens.color.ink[950], fontSize: '1.3rem', fontWeight: 750, lineHeight: 1.25 }}
        >
          {article.title}
        </Typography>

        <Typography sx={{ color: themeTokens.color.ink[700], fontSize: '0.9rem', lineHeight: 1.55 }}>
          {article.summary}
        </Typography>

        <Box sx={{ display: 'flex', justifyContent: 'flex-end' }}>
          <ReadMore article={article} onOpen={onOpen} />
        </Box>
      </Box>
    </Box>
  );
}

function ArticleCard({ article, onOpen }: { article: NewsArticle; onOpen: () => void }) {
  return (
    <Box
      component="article"
      sx={{
        ...cardSurface(article),
        display: 'flex',
        flexDirection: 'column',
        width: '100%',
        transition: 'box-shadow 160ms ease',
        '&:hover': { boxShadow: themeTokens.shadow.interactive },
      }}
    >
      <NewsCover
        scene={article.scene}
        src={article.coverImage}
        alt={article.coverAlt}
        height={130}
      />

      <Box sx={{ display: 'flex', flexDirection: 'column', flexGrow: 1, gap: 1, p: 2 }}>
        <NewsItemMeta article={article} />

        <Typography
          component="h3"
          sx={{ color: themeTokens.color.ink[950], fontSize: '0.98rem', fontWeight: 750, lineHeight: 1.3 }}
        >
          {article.title}
        </Typography>

        <Typography
          sx={{
            display: '-webkit-box',
            overflow: 'hidden',
            color: themeTokens.color.ink[600],
            fontSize: '0.82rem',
            lineHeight: 1.5,
            WebkitBoxOrient: 'vertical',
            WebkitLineClamp: 3,
          }}
        >
          {article.summary}
        </Typography>

        <Box sx={{ display: 'flex', justifyContent: 'flex-end', mt: 'auto' }}>
          <ReadMore article={article} onOpen={onOpen} />
        </Box>
      </Box>
    </Box>
  );
}
