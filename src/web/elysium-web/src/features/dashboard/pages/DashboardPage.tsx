import {
  Alert,
  Box,
  Card,
  CardContent,
  Stack,
  Typography,
} from '@mui/material';

export function DashboardPage() {
  return (
    <Stack spacing={3}>
      <Box>
        <Typography component="h1" variant="h1">
          Elysium frontend foundation
        </Typography>

        <Typography
          color="text.secondary"
          sx={{ mt: 1 }}
        >
          Humanitarian crisis coordination workspace
        </Typography>
      </Box>

      <Alert severity="info">
        LEAD-006 foundation is active. The final interface will
        be implemented from the approved Figma design.
      </Alert>

      <Card>
        <CardContent>
          <Stack spacing={1}>
            <Typography component="h2" variant="h2">
              Foundation status
            </Typography>

            <Typography>
              React, routing, Material UI, TanStack Query and the
              central API boundary are ready for development.
            </Typography>
          </Stack>
        </CardContent>
      </Card>
    </Stack>
  );
}