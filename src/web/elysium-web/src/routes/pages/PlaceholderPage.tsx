import {
  Button,
  Paper,
  Typography,
} from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { routePaths } from '../routePaths';

interface PlaceholderPageProps {
  title: string;
  description: string;
  issue: string;
}

export function PlaceholderPage({
  title,
  description,
  issue,
}: PlaceholderPageProps) {
  return (
    <Paper
      component="section"
      elevation={0}
      sx={{
        maxWidth: 760,
        mt: 3,
        p: {
          xs: 3,
          md: 5,
        },
      }}
    >
      <Typography component="p" sx={{ color: 'secondary.main', fontWeight: 750 }}>
        Planned under {issue}
      </Typography>

      <Typography component="h1" variant="h2" sx={{ mt: 1 }}>
        {title}
      </Typography>

      <Typography sx={{ mt: 1.5 }}>
        {description}
      </Typography>

      <Button
        component={RouterLink}
        to={routePaths.dashboard}
        variant="contained"
        sx={{ mt: 3 }}
      >
        Return home
      </Button>
    </Paper>
  );
}
