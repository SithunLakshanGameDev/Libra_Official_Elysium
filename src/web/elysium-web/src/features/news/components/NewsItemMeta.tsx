import { Box, Typography } from '@mui/material';

import { StatusChip } from '../../../components/page/Badges';
import { themeTokens } from '../../../theme/tokens';
import type { NewsArticle } from '../types';
import {
  alertIcon,
  categoryMeta,
  sourceMeta,
  stateMeta,
} from './newsLabels';

/**
 * Type, source, time, area and (for alerts) effective period of one item.
 * Severity is carried by an icon and the word "Critical", never by colour alone.
 */
export function NewsItemMeta({
  article,
  showArea = true,
}: {
  article: NewsArticle;
  showArea?: boolean;
}) {
  const category = categoryMeta[article.category];
  const source = sourceMeta[article.source];

  return (
    <Box sx={{ display: 'grid', gap: 0.75 }}>
      <Box sx={{ display: 'flex', flexWrap: 'wrap', alignItems: 'center', gap: 0.75 }}>
        <StatusChip
          tone={category.tone}
          label={category.label}
          icon={article.category === 'alert' ? alertIcon : undefined}
        />

        {article.state !== 'active' && (
          <StatusChip
            tone={stateMeta[article.state].tone}
            label={stateMeta[article.state].label}
            icon={stateMeta[article.state].icon}
          />
        )}

        <Typography
          component="span"
          sx={{ color: themeTokens.color.ink[600], fontSize: '0.74rem' }}
        >
          {article.publishedLabel}
        </Typography>
      </Box>

      <Box sx={{ display: 'flex', flexWrap: 'wrap', alignItems: 'center', columnGap: 1, rowGap: 0.25 }}>
        <StatusChip tone={source.tone} label={source.label} icon={source.icon} />

        {showArea && (
          <Typography
            component="span"
            sx={{ color: themeTokens.color.ink[700], fontSize: '0.74rem', fontWeight: 600 }}
          >
            {article.affectedArea}
          </Typography>
        )}
      </Box>

      {article.effectiveLabel && (
        <Typography
          sx={{ color: themeTokens.color.ink[800], fontSize: '0.76rem', fontWeight: 650 }}
        >
          {article.effectiveLabel}
        </Typography>
      )}
    </Box>
  );
}

/** Explains a correction or withdrawal in words, above the article text. */
export function NewsStateNote({ article }: { article: NewsArticle }) {
  if (article.state === 'active' || !article.stateNote) {
    return null;
  }

  const meta = stateMeta[article.state];

  return (
    <Box
      role="note"
      sx={{
        display: 'flex',
        gap: 1,
        alignItems: 'flex-start',
        mt: 1.5,
        p: 1.5,
        borderRadius: '12px',
        border: `1px solid ${themeTokens.color.line.default}`,
        backgroundColor: 'rgba(255, 242, 220, 0.6)',
        color: themeTokens.color.ink[900],
        fontSize: '0.86rem',
        lineHeight: 1.5,
        '& svg': { fontSize: 20, flexShrink: 0, mt: '1px' },
      }}
    >
      <Box component="span" aria-hidden="true" sx={{ display: 'inline-flex' }}>
        {meta.icon}
      </Box>
      <span>{article.stateNote}</span>
    </Box>
  );
}
