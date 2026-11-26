import { CheckCircleRounded, RadioButtonUncheckedRounded } from '@mui/icons-material';
import { Box, Typography } from '@mui/material';

import { visuallyHidden } from '../../../components/a11y/visuallyHidden';
import { themeTokens } from '../../../theme/tokens';
import { passwordRules } from '../schemas/signupSchema';

interface PasswordRequirementsProps {
  id: string;
  password: string;
}

/**
 * Updates as the person types. Each rule says "met" or "not met" in words as
 * well as with an icon, so it never depends on colour, and the list is a
 * polite live region so changes are announced without interrupting.
 */
export function PasswordRequirements({ id, password }: PasswordRequirementsProps) {
  return (
    <Box id={id} sx={{ mt: 0.5 }}>
      <Typography sx={{ fontSize: '0.8rem', fontWeight: 650, color: themeTokens.color.ink[800] }}>
        Your password needs:
      </Typography>

      <Box component="ul" aria-live="polite" sx={{ m: 0, mt: 0.5, p: 0, listStyle: 'none', display: 'grid', gap: 0.25 }}>
        {passwordRules.map((rule) => {
          const met = rule.test(password);

          return (
            <Box
              component="li"
              key={rule.id}
              sx={{
                display: 'flex',
                alignItems: 'center',
                gap: 0.75,
                fontSize: '0.82rem',
                color: met ? themeTokens.color.ink[950] : themeTokens.color.ink[700],
                '& svg': { fontSize: 18 },
              }}
            >
              {met ? (
                <CheckCircleRounded aria-hidden="true" sx={{ color: '#13795B' }} />
              ) : (
                <RadioButtonUncheckedRounded aria-hidden="true" />
              )}
              {rule.label}
              <Box component="span" sx={visuallyHidden}>
                {met ? ' (met)' : ' (not met yet)'}
              </Box>
            </Box>
          );
        })}
      </Box>
    </Box>
  );
}
