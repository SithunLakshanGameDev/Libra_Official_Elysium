import { AlertTriangle, MapPinned, Newspaper, Search } from 'lucide-react';
import {
  Box,
  Button,
  ButtonBase,
  Stack,
  Typography,
} from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { usePublicAlerts } from '../../assistance/api/emergencyOpsApi';
import { ElysiumMark } from '../../../components/brand/ElysiumMark';
import { PageCard } from '../../../components/page/PageCard';
import { PageHeader } from '../../../components/layout/PageHeader';
import { newsArticles } from '../../news/data/newsArticles';
import { routePaths } from '../../../routes/routePaths';
import { primaryButtonSx, softButtonSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';

const latestNews = newsArticles.slice(0, 3);

export function PublicHomePage() {
  const liveAlerts = usePublicAlerts();

  return (
    <Box sx={{ display: 'grid', gap: 2.5 }}>
      <PageCard labelledBy="public-home-title">
        <Stack
          spacing={2.5}
          sx={{
            alignItems: { xs: 'stretch', md: 'flex-start' },
            py: { xs: 1, md: 2 },
          }}
        >
          <Stack direction="row" spacing={1.5} sx={{ alignItems: 'center' }}>
            <ElysiumMark size={48} />
            <Box>
              <Typography
                id="public-home-title"
                component="h1"
                sx={{
                  fontFamily: themeTokens.typography.heading,
                  fontWeight: 800,
                  fontSize: { xs: '1.6rem', md: '2rem' },
                  color: 'var(--text-primary)',
                  letterSpacing: '-0.02em',
                  lineHeight: 1.15,
                }}
              >
                Elysium
              </Typography>
              <Typography sx={{ color: 'var(--text-secondary)', mt: 0.5 }}>
                Official disaster information and emergency assistance coordination.
              </Typography>
            </Box>
          </Stack>

          <Box
            sx={{
              display: 'flex',
              alignItems: 'flex-start',
              gap: 1.5,
              p: 2,
              borderRadius: themeTokens.radius.card,
              border: '1px solid var(--danger-border)',
              backgroundColor: 'var(--danger-bg)',
            }}
          >
            <AlertTriangle size={22} strokeWidth={2} color="var(--critical)" aria-hidden="true" />
            <Box sx={{ minWidth: 0 }}>
              <Typography sx={{ fontWeight: 700, color: 'var(--critical)' }}>
                Immediate danger
              </Typography>
              <Typography sx={{ color: 'var(--text-secondary)', mt: 0.5 }}>
                Call local emergency services first. You can also submit a high-priority
                emergency request without creating an account.
              </Typography>
              <Button
                component={RouterLink}
                to={routePaths.emergency}
                variant="contained"
                sx={{ ...primaryButtonSx, mt: 1.5 }}
              >
                Request emergency assistance
              </Button>
            </Box>
          </Box>

          <Stack
            direction={{ xs: 'column', sm: 'row' }}
            spacing={1.25}
            sx={{ width: '100%' }}
          >
            <Button
              component={RouterLink}
              to={routePaths.map}
              variant="outlined"
              startIcon={<MapPinned size={18} strokeWidth={1.75} />}
              sx={{ ...softButtonSx, flex: 1 }}
            >
              Situation map
            </Button>
            <Button
              component={RouterLink}
              to={routePaths.track}
              variant="outlined"
              startIcon={<Search size={18} strokeWidth={1.75} />}
              sx={{ ...softButtonSx, flex: 1 }}
            >
              Track a request
            </Button>
            <Button
              component={RouterLink}
              to={routePaths.news}
              variant="outlined"
              startIcon={<Newspaper size={18} strokeWidth={1.75} />}
              sx={{ ...softButtonSx, flex: 1 }}
            >
              Official updates
            </Button>
          </Stack>
        </Stack>
      </PageCard>

      {(liveAlerts.data ?? []).length > 0 && (
        <PageCard labelledBy="live-alerts-title">
          <Typography id="live-alerts-title" sx={{ fontWeight: 800, mb: 1 }}>
            Active public alerts
          </Typography>
          <Stack spacing={1}>
            {liveAlerts.data!.slice(0, 2).map((alert) => (
              <Box
                key={alert.id}
                sx={{
                  p: 1.5,
                  borderRadius: themeTokens.radius.card,
                  border: '1px solid var(--warning-border, var(--danger-border))',
                  backgroundColor: 'var(--warning-bg, var(--danger-bg))',
                }}
              >
                <Typography sx={{ fontWeight: 700 }}>{alert.title}</Typography>
                <Typography sx={{ color: 'var(--text-secondary)', mt: 0.5 }}>
                  {alert.body}
                </Typography>
              </Box>
            ))}
          </Stack>
        </PageCard>
      )}

      <PageCard labelledBy="public-updates-title">
        <PageHeader
          id="public-updates-title"
          title="Latest official announcements"
          subtitle="Public updates from verified sources. Open News for the full feed."
        />

        <Box
          sx={{
            display: 'grid',
            gap: 1.25,
            mt: 2,
          }}
        >
          {latestNews.map((article) => (
            <ButtonBase
              key={article.id}
              component={RouterLink}
              to={`${routePaths.news}/${article.id}`}
              sx={{
                display: 'block',
                textAlign: 'left',
                p: 1.75,
                borderRadius: themeTokens.radius.control,
                border: '1px solid var(--border-color)',
                backgroundColor: 'var(--panel-bg-strong)',
                color: 'inherit',
                transition: `background-color ${themeTokens.motion.standard}ms ${themeTokens.motion.easeOut}`,
                '&:hover': {
                  backgroundColor: 'var(--surface-hover)',
                },
              }}
            >
              <Typography
                sx={{
                  fontSize: '0.75rem',
                  fontWeight: 700,
                  letterSpacing: '0.06em',
                  textTransform: 'uppercase',
                  color:
                    article.category === 'alert'
                      ? 'var(--critical)'
                      : 'var(--text-muted)',
                }}
              >
                {article.category === 'alert' ? 'Alert' : 'Update'} · {article.publishedLabel}
              </Typography>
              <Typography
                sx={{
                  mt: 0.75,
                  fontFamily: themeTokens.typography.heading,
                  fontWeight: 700,
                  color: 'var(--text-primary)',
                }}
              >
                {article.title}
              </Typography>
              <Typography sx={{ mt: 0.5, color: 'var(--text-secondary)', fontSize: '0.9rem' }}>
                {article.summary}
              </Typography>
            </ButtonBase>
          ))}
        </Box>
      </PageCard>
    </Box>
  );
}
