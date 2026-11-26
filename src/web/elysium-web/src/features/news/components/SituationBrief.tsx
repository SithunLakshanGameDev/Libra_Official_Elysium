import {
  ArrowForwardRounded,
  ChevronRightRounded,
  SensorsRounded,
} from '@mui/icons-material';
import { Box, Button, Paper, Typography } from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import medicalImage from '../../../assets/brief/medical.jpg';
import rainfallImage from '../../../assets/brief/rainfall.jpg';
import shelterImage from '../../../assets/brief/shelter.jpg';
import { StatusChip } from '../../../components/page/Badges';
import { newsDetailsPath, routePaths } from '../../../routes/routePaths';
import { cardSurfaceSx, sectionIconSx } from '../../../theme/surfaces';
import type { Tone } from '../../../theme/tones';
import { themeTokens } from '../../../theme/tokens';
import { newsArticles } from '../data/newsArticles';
import type { NewsArticle, NewsCategory } from '../types';
import { alertIcon, sourceMeta } from './newsLabels';

/**
 * The brief separates three kinds of public information, each with its own
 * wording and icon so the difference never depends on colour.
 */
const briefKinds: Record<
  NewsCategory,
  { label: string; tone: Tone; showAlertIcon: boolean }
> = {
  alert: { label: 'Critical alert', tone: 'red', showAlertIcon: true },
  update: { label: 'Operational update', tone: 'gold', showAlertIcon: false },
  elysium: { label: 'Verified news', tone: 'blue', showAlertIcon: false },
  story: { label: 'Verified news', tone: 'blue', showAlertIcon: false },
};

/** Which published items appear in the brief, and the picture for each. */
const briefSelection: Array<{ id: string; imageSrc: string }> = [
  { id: 'rainfall-warning-kandy', imageSrc: rainfallImage },
  { id: 'temporary-shelter-opened', imageSrc: shelterImage },
  { id: 'medical-deployment-matale', imageSrc: medicalImage },
];

interface BriefEntry {
  article: NewsArticle;
  imageSrc: string;
}

const briefEntries: BriefEntry[] = briefSelection.flatMap(
  ({ id, imageSrc }) => {
    const article = newsArticles.find((item) => item.id === id);

    return article ? [{ article, imageSrc }] : [];
  },
);

export function SituationBrief() {
  return (
    <Paper
      component="section"
      elevation={0}
      aria-labelledby="situation-brief-title"
      sx={{ ...cardSurfaceSx, p: 2 }}
    >
      <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5 }}>
        <Box aria-hidden="true" sx={sectionIconSx}>
          <SensorsRounded />
        </Box>

        <Typography
          id="situation-brief-title"
          component="h2"
          sx={{
            flexGrow: 1,
            minWidth: 0,
            color: themeTokens.color.ink[950],
            fontSize: '1.12rem',
            fontWeight: 750,
            lineHeight: 1.25,
            whiteSpace: 'nowrap',
          }}
        >
          Situation Brief
        </Typography>

        <Button
          component={RouterLink}
          to={routePaths.news}
          size="small"
          endIcon={<ArrowForwardRounded />}
          sx={{
            flexShrink: 0,
            minWidth: 0,
            minHeight: 44,
            px: 1,
            color: themeTokens.color.focus,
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
          fontSize: '0.76rem',
          lineHeight: 1.45,
        }}
      >
        Verified alerts, official updates and stories that matter to your
        safety and community.
      </Typography>

      <Box
        component="ul"
        sx={{
          m: 0,
          mt: 1.5,
          p: 0,
          listStyle: 'none',
          overflow: 'hidden',
          borderRadius: '16px',
          border: `1px solid ${themeTokens.color.line.subtle}`,
          backgroundColor: 'rgba(255, 255, 255, 0.55)',
        }}
      >
        {briefEntries.map((entry) => (
          <BriefItem key={entry.article.id} entry={entry} />
        ))}
      </Box>
    </Paper>
  );
}

function BriefItem({ entry }: { entry: BriefEntry }) {
  const { article, imageSrc } = entry;
  const kind = briefKinds[article.category];
  const source = sourceMeta[article.source];

  return (
    <Box
      component="li"
      sx={{
        borderBottom: `1px solid ${themeTokens.color.line.subtle}`,
        '&:last-of-type': { borderBottom: 0 },
      }}
    >
      <Box
        component={RouterLink}
        to={newsDetailsPath(article.id)}
        sx={{
          display: 'grid',
          gridTemplateColumns: '78px minmax(0, 1fr) 18px',
          alignItems: 'center',
          gap: 1.5,
          px: 1.25,
          py: 1.25,
          color: 'inherit',
          textDecoration: 'none',
          '&:hover': { backgroundColor: 'rgba(122, 105, 231, 0.06)' },
        }}
      >
        <Box
          component="img"
          src={imageSrc}
          alt=""
          width={78}
          height={96}
          loading="lazy"
          sx={{
            display: 'block',
            width: 78,
            height: 96,
            objectFit: 'cover',
            borderRadius: '12px',
            boxShadow: '0 6px 16px rgba(60, 55, 94, 0.16)',
          }}
        />

        <Box sx={{ minWidth: 0, display: 'grid', gap: 0.5 }}>
          <Box sx={{ display: 'flex', flexWrap: 'wrap', alignItems: 'center', columnGap: 1, rowGap: 0.25 }}>
            <StatusChip
              tone={kind.tone}
              label={kind.label}
              icon={kind.showAlertIcon ? alertIcon : undefined}
            />

            <Typography
              component="time"
              sx={{ color: themeTokens.color.ink[600], fontSize: '0.7rem', whiteSpace: 'nowrap' }}
            >
              {article.publishedLabel}
            </Typography>
          </Box>

          <Typography
            sx={{
              display: '-webkit-box',
              overflow: 'hidden',
              color: themeTokens.color.ink[950],
              fontSize: '0.9rem',
              fontWeight: 750,
              lineHeight: 1.25,
              WebkitBoxOrient: 'vertical',
              WebkitLineClamp: 2,
            }}
          >
            {article.title}
          </Typography>

          <Typography
            sx={{
              display: '-webkit-box',
              overflow: 'hidden',
              color: themeTokens.color.ink[600],
              fontSize: '0.74rem',
              lineHeight: 1.4,
              WebkitBoxOrient: 'vertical',
              WebkitLineClamp: 3,
            }}
          >
            {article.summary}
          </Typography>

          {/* Provenance is shown on every item. */}
          <Typography sx={{ color: themeTokens.color.ink[700], fontSize: '0.7rem', fontWeight: 650 }}>
            Source: {source.label}
          </Typography>
        </Box>

        <ChevronRightRounded
          aria-hidden="true"
          sx={{ color: themeTokens.color.focus, fontSize: 22, ml: -0.5 }}
        />
      </Box>
    </Box>
  );
}
