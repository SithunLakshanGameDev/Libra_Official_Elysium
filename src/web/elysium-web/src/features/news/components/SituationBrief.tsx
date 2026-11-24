import {
  ArrowRight,
  BadgeCheck,
  ChevronDown,
  ChevronUp,
  Radio,
  TriangleAlert,
} from 'lucide-react';
import {
  Box,
  Button,
  ButtonBase,
  Collapse,
  Paper,
  Typography,
} from '@mui/material';
import { useMemo, useState, useSyncExternalStore, type ReactNode } from 'react';
import { Link as RouterLink } from 'react-router-dom';

import { StatusChip } from '../../../components/page/Badges';
import { FilterChips } from '../../../components/page/Controls';
import { newsDetailsPath, routePaths } from '../../../routes/routePaths';
import { interactiveTransitionSx } from '../../../theme/motion';
import { cardSurfaceSx, sectionIconSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import {
  briefKindForCategory,
  briefKindMeta,
  countBriefByFilter,
  filterBriefArticles,
  getBriefArticles,
  type BriefFilter,
  type BriefKind,
} from '../data/briefFeed';
import type { NewsArticle } from '../types';
import {
  getBriefReadSnapshot,
  markBriefArticleRead,
  subscribeBriefRead,
} from '../state/briefReadStore';
import { sourceMeta, stateMeta } from './newsLabels';

const kindIcon: Record<BriefKind, ReactNode> = {
  critical: <TriangleAlert size={14} strokeWidth={2} aria-hidden="true" />,
  operational: <Radio size={14} strokeWidth={2} aria-hidden="true" />,
  verified: <BadgeCheck size={14} strokeWidth={2} aria-hidden="true" />,
};

export function SituationBrief() {
  const [filter, setFilter] = useState<BriefFilter>('all');
  const articles = useMemo(() => getBriefArticles(), []);
  const visible = useMemo(
    () => filterBriefArticles(articles, filter),
    [articles, filter],
  );

  const filterOptions = useMemo(
    () => [
      {
        value: 'all' as const,
        label: 'All',
        count: countBriefByFilter(articles, 'all'),
      },
      {
        value: 'critical' as const,
        label: 'Critical',
        count: countBriefByFilter(articles, 'critical'),
      },
      {
        value: 'operational' as const,
        label: 'Operational',
        count: countBriefByFilter(articles, 'operational'),
      },
      {
        value: 'verified' as const,
        label: 'Verified',
        count: countBriefByFilter(articles, 'verified'),
      },
    ],
    [articles],
  );

  return (
    <Paper
      component="section"
      elevation={0}
      aria-labelledby="situation-brief-title"
      sx={{ ...cardSurfaceSx, p: 2 }}
    >
      <Box
        sx={{
          display: 'flex',
          flexWrap: 'wrap',
          alignItems: 'center',
          gap: 1.5,
          minWidth: 0,
        }}
      >
        <Box aria-hidden="true" sx={sectionIconSx}>
          <Radio size={20} strokeWidth={1.75} />
        </Box>

        <Typography
          id="situation-brief-title"
          component="h2"
          sx={{
            flexGrow: 1,
            minWidth: 0,
            color: themeTokens.color.ink[900],
            fontFamily: themeTokens.typography.heading,
            fontSize: '1.125rem',
            fontWeight: 700,
            lineHeight: 1.35,
            overflowWrap: 'anywhere',
          }}
        >
          Situation Brief
        </Typography>

        <Button
          component={RouterLink}
          to={routePaths.news}
          size="small"
          endIcon={<ArrowRight size={16} strokeWidth={1.75} />}
          sx={{
            flexShrink: 0,
            minWidth: 0,
            minHeight: 44,
            px: 1,
            color: themeTokens.color.brand.teal,
            fontSize: '0.8rem',
          }}
        >
          View All
        </Button>
      </Box>

      <Typography
        sx={{
          mt: 1,
          color: themeTokens.color.ink[600],
          fontSize: '0.78rem',
          lineHeight: 1.45,
        }}
      >
        Verified public notices: critical alerts, operational updates, and
        trusted reports.
      </Typography>

      <Box sx={{ mt: 1.5 }}>
        <FilterChips
          value={filter}
          onChange={setFilter}
          options={filterOptions}
          ariaLabel="Situation brief filters"
        />
      </Box>

      <Box
        component="ul"
        id="situation-brief-panel"
        sx={{
          m: 0,
          mt: 1.5,
          p: 0,
          listStyle: 'none',
          overflow: 'hidden',
          borderRadius: themeTokens.radius.control,
          border: `1px solid ${themeTokens.color.line.default}`,
          backgroundColor: 'var(--text-inverse)',
        }}
      >
        {visible.length === 0 ? (
          <Box
            component="li"
            sx={{
              px: 1.5,
              py: 2,
              color: themeTokens.color.ink[600],
              fontSize: '0.8rem',
            }}
          >
            No notices in this category right now.
          </Box>
        ) : (
          visible.map((article) => (
            <BriefAlertCard key={article.id} article={article} />
          ))
        )}
      </Box>
    </Paper>
  );
}

function BriefAlertCard({ article }: { article: NewsArticle }) {
  const [expanded, setExpanded] = useState(false);
  const readSnapshot = useSyncExternalStore(
    subscribeBriefRead,
    getBriefReadSnapshot,
    getBriefReadSnapshot,
  );
  const unread = !readSnapshot.has(article.id);

  const kind = briefKindForCategory(article.category);
  const meta = briefKindMeta[kind];
  const source = sourceMeta[article.source];
  const state =
    article.state === 'active' ? null : stateMeta[article.state];

  const markRead = () => markBriefArticleRead(article.id);

  const toggleExpand = () => {
    setExpanded((open) => !open);
    markRead();
  };

  return (
    <Box
      component="li"
      sx={{
        borderBottom: `1px solid ${themeTokens.color.line.default}`,
        backgroundColor: 'var(--text-inverse)',
        '&:last-of-type': { borderBottom: 0 },
      }}
    >
      <Box
        sx={{
          display: 'grid',
          gap: 0.75,
          px: 1.5,
          py: 1.35,
        }}
      >
        <Box
          sx={{
            display: 'flex',
            flexWrap: 'wrap',
            alignItems: 'center',
            gap: 0.75,
          }}
        >
          <StatusChip
            tone={meta.tone}
            label={meta.label}
            icon={kindIcon[kind]}
          />

          {state ? (
            <StatusChip tone={state.tone} label={state.label} icon={state.icon} />
          ) : null}

          {unread ? (
            <Typography
              component="span"
              aria-label="Unread notice"
              sx={{
                position: 'relative',
                display: 'inline-flex',
                alignItems: 'center',
                gap: 0.5,
                color: themeTokens.color.brand.teal,
                fontSize: '0.7rem',
                fontWeight: 700,
              }}
            >
              <Box
                component="span"
                aria-hidden="true"
                sx={{
                  width: 6,
                  height: 6,
                  borderRadius: '50%',
                  backgroundColor: 'currentColor',
                  animation: `elysium-unread-pulse ${themeTokens.motion.deliberate * 4}ms ${themeTokens.motion.easeInOut} 2`,
                  '@keyframes elysium-unread-pulse': {
                    '0%, 100%': { opacity: 1 },
                    '50%': { opacity: 0.35 },
                  },
                }}
              />
              New
            </Typography>
          ) : null}

          <Typography
            component="time"
            sx={{
              ml: 'auto',
              color: themeTokens.color.ink[600],
              fontSize: '0.7rem',
              whiteSpace: 'nowrap',
            }}
          >
            {article.publishedLabel}
          </Typography>
        </Box>

        <Typography
          component="h3"
          sx={{
            m: 0,
            color: themeTokens.color.ink[900],
            fontFamily: themeTokens.typography.heading,
            fontSize: kind === 'critical' ? '0.95rem' : '0.875rem',
            fontWeight: kind === 'critical' ? 800 : 700,
            lineHeight: 1.4,
            letterSpacing: kind === 'critical' ? '-0.01em' : undefined,
            overflowWrap: 'anywhere',
          }}
        >
          {article.title}
        </Typography>

        <Collapse in={!expanded} timeout={themeTokens.motion.standard}>
          <Typography
            sx={{
              display: '-webkit-box',
              overflow: 'hidden',
              color: themeTokens.color.ink[600],
              fontSize: '0.76rem',
              lineHeight: 1.5,
              overflowWrap: 'anywhere',
              WebkitBoxOrient: 'vertical',
              WebkitLineClamp: 2,
            }}
          >
            {article.summary}
          </Typography>
        </Collapse>

        <Collapse in={expanded} timeout={themeTokens.motion.standard}>
          <Box sx={{ display: 'grid', gap: 0.75 }}>
            <Typography
              sx={{
                color: themeTokens.color.ink[600],
                fontSize: '0.76rem',
                lineHeight: 1.5,
                overflowWrap: 'anywhere',
              }}
            >
              {article.summary}
            </Typography>

            {article.stateNote ? (
              <Typography
                sx={{
                  color: themeTokens.color.ink[700],
                  fontSize: '0.74rem',
                  lineHeight: 1.45,
                  fontWeight: 500,
                }}
              >
                {article.stateNote}
              </Typography>
            ) : null}
          </Box>
        </Collapse>

        <Typography
          sx={{
            color: themeTokens.color.ink[700],
            fontSize: '0.7rem',
            fontWeight: 600,
          }}
        >
          Source: {source.label}
        </Typography>

        <Box
          sx={{
            display: 'flex',
            flexWrap: 'wrap',
            alignItems: 'center',
            gap: 1,
            mt: 0.25,
          }}
        >
          <ButtonBase
            onClick={toggleExpand}
            aria-expanded={expanded}
            sx={{
              display: 'inline-flex',
              alignItems: 'center',
              gap: 0.4,
              minHeight: 32,
              px: 0.25,
              borderRadius: themeTokens.radius.control,
              color: themeTokens.color.ink[700],
              fontSize: '0.74rem',
              fontWeight: 600,
              ...interactiveTransitionSx,
              '&:hover': {
                color: themeTokens.color.ink[900],
                backgroundColor: themeTokens.color.canvas.cool,
              },
              '&:active': {
                backgroundColor: themeTokens.color.brand.tealSoft,
              },
            }}
          >
            {expanded ? 'Show less' : 'Show more'}
            {expanded ? (
              <ChevronUp size={14} strokeWidth={2} aria-hidden="true" />
            ) : (
              <ChevronDown size={14} strokeWidth={2} aria-hidden="true" />
            )}
          </ButtonBase>

          <Button
            component={RouterLink}
            to={newsDetailsPath(article.id)}
            size="small"
            onClick={markRead}
            sx={{
              minHeight: 32,
              px: 1,
              ml: 'auto',
              color: themeTokens.color.brand.teal,
              fontSize: '0.74rem',
              fontWeight: 600,
            }}
          >
            View details
          </Button>
        </Box>
      </Box>
    </Box>
  );
}
