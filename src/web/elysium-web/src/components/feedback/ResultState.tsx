import type { ReactNode } from 'react';

import { Box, Typography } from '@mui/material';

import { themeTokens } from '../../theme/tokens';
import { AccentIcon } from '../page/Badges';
import { resultPresentation } from './resultPresentation';
import type { ResultKind } from './resultPresentation';

interface ResultStateProps {
  kind: ResultKind;
  /** Override the default wording only when the page has something more specific to say. */
  title?: string;
  message?: string;
  /** Buttons or links. Keep them to one or two. */
  actions?: ReactNode;
  /** `h1` when this replaces a whole page, `h2` inside a page region. */
  headingLevel?: 'h1' | 'h2';
}

/**
 * One presentation for every non-happy outcome: success, 401, 403, 404, 409,
 * 422 and generic failure. Pages choose a `kind`; wording stays consistent.
 */
export function ResultState({
  kind,
  title,
  message,
  actions,
  headingLevel = 'h2',
}: ResultStateProps) {
  const presentation = resultPresentation[kind];

  return (
    <Box
      role={presentation.urgent ? 'alert' : 'status'}
      data-result-kind={kind}
      sx={{
        display: 'grid',
        justifyItems: 'center',
        gap: 1.5,
        maxWidth: 520,
        mx: 'auto',
        px: 2,
        py: 6,
        textAlign: 'center',
      }}
    >
      <AccentIcon tone={presentation.tone} size={64} round>
        {presentation.icon}
      </AccentIcon>

      <Typography
        component={headingLevel}
        sx={{
          color: themeTokens.color.ink[950],
          fontSize: headingLevel === 'h1' ? '1.5rem' : '1.15rem',
          fontWeight: 750,
          lineHeight: 1.25,
        }}
      >
        {title ?? presentation.title}
      </Typography>

      <Typography
        sx={{
          color: themeTokens.color.ink[700],
          fontSize: '0.92rem',
          lineHeight: 1.6,
        }}
      >
        {message ?? presentation.message}
      </Typography>

      {actions && (
        <Box
          sx={{
            display: 'flex',
            flexWrap: 'wrap',
            justifyContent: 'center',
            gap: 1.25,
            mt: 1,
          }}
        >
          {actions}
        </Box>
      )}
    </Box>
  );
}
