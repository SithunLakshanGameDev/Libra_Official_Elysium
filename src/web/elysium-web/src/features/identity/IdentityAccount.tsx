import { Button } from '@mui/material';

import { ProfileIdentity } from '../../components/layout/ProfileIdentity';
import { useAccount } from '../../hooks/useAccount';
import { themeTokens } from '../../theme/tokens';
import { useSignInDialog } from './context/SignInDialogContext';

export function IdentityAccount() {
  const { account, primaryRole, isSignedIn } = useAccount();
  const { openAccount, openSignIn } = useSignInDialog();

  if (isSignedIn && account) {
    return (
      <ProfileIdentity
        displayName={account.displayName}
        role={primaryRole}
        onOpenAccount={openAccount}
      />
    );
  }

  return (
    <Button
      onClick={() => openSignIn()}
      aria-haspopup="dialog"
      sx={{
        minHeight: 40,
        px: 2,
        borderRadius: themeTokens.radius.control,
        color: themeTokens.color.ink[900],
        border: `1px solid ${themeTokens.color.line.default}`,
        backgroundColor: 'var(--panel-bg-strong)',
        '&:hover': {
          backgroundColor: themeTokens.color.canvas.cool,
          borderColor: themeTokens.color.line.strong,
        },
      }}
    >
      Sign in
    </Button>
  );
}
