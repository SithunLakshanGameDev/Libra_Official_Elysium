import { Alert, AlertTitle } from '@mui/material';

interface SampleDataNoticeProps {
  title?: string;
  children?: string;
}

export function SampleDataNotice({
  title = 'Sample data',
  children = 'This section uses demonstration content. It is not connected to a live service yet.',
}: SampleDataNoticeProps) {
  return (
    <Alert
      severity="info"
      variant="outlined"
      sx={{
        borderColor: 'var(--border-color)',
        backgroundColor: 'var(--surface-hover)',
        color: 'var(--text-primary)',
        '& .MuiAlert-icon': { color: 'var(--information)' },
      }}
    >
      <AlertTitle sx={{ fontWeight: 700, mb: 0.25 }}>{title}</AlertTitle>
      {children}
    </Alert>
  );
}
