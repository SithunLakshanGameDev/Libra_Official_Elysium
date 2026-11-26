import { Button, CircularProgress } from '@mui/material';

import { themeTokens } from '../../../theme/tokens';

interface SubmitButtonProps {
  pending: boolean;
  idleLabel: string;
  pendingLabel: string;
}

/** Full-width rose action, disabled and showing progress while the request runs. */
export function SubmitButton({ pending, idleLabel, pendingLabel }: SubmitButtonProps) {
  return (
    <Button
      type="submit"
      variant="contained"
      fullWidth
      disabled={pending}
      aria-busy={pending}
      startIcon={pending ? <CircularProgress size={18} color="inherit" aria-hidden="true" /> : undefined}
      sx={{
        minHeight: 48,
        borderRadius: themeTokens.radius.pill,
        fontWeight: 700,
        background: themeTokens.gradient.roseAction,
        boxShadow: '0 10px 22px rgba(225, 77, 125, 0.26)',
        '&:hover': { background: themeTokens.gradient.roseAction, filter: 'brightness(0.96)' },
        '&.Mui-disabled': { color: '#FFFFFF', opacity: 0.8 },
      }}
    >
      {pending ? pendingLabel : idleLabel}
    </Button>
  );
}
