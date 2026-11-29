import { ArrowRight } from 'lucide-react';
import { Box, Button, Typography } from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { PageLayout } from '../layout/PageLayout';
import { PageHeader } from '../layout/PageHeader';
import { PageCard } from './PageCard';
import { routePaths } from '../../routes/routePaths';
import { themeTokens } from '../../theme/tokens';

interface ComingSoonPageProps {
  title: string;
  description: string;
}

export function ComingSoonPage({ title, description }: ComingSoonPageProps) {
  return (
    <PageLayout>
      <PageCard>
        <PageHeader title={title} subtitle={description} />
        <Box sx={{ mt: 2 }}>
          <Typography
            sx={{
              color: themeTokens.color.ink[700],
              fontSize: '0.9rem',
              lineHeight: 1.5,
            }}
          >
            This area is being connected to live operational services. Check back
            soon or return to your dashboard.
          </Typography>
          <Button
            component={RouterLink}
            to={routePaths.dashboard}
            variant="contained"
            endIcon={<ArrowRight size={16} strokeWidth={1.75} />}
            sx={{ mt: 2.5, minHeight: 44 }}
          >
            Back to dashboard
          </Button>
        </Box>
      </PageCard>
    </PageLayout>
  );
}