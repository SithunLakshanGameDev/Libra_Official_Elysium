import { forwardRef } from 'react';

import { Alert, AlertTitle, Box, Link } from '@mui/material';

export interface SummaryItem {
  /** DOM id of the field to move to. */
  fieldId: string;
  message: string;
}

interface FormErrorSummaryProps {
  items: SummaryItem[];
}

/**
 * Appears after a failed submit. It receives focus so a screen reader reads it
 * straight away, and each entry moves focus to the field it describes.
 */
export const FormErrorSummary = forwardRef<HTMLDivElement, FormErrorSummaryProps>(
  function FormErrorSummary({ items }, ref) {
    if (items.length === 0) {
      return null;
    }

    return (
      <Alert
        ref={ref}
        severity="error"
        role="alert"
        tabIndex={-1}
        sx={{ mb: 2, '&:focus-visible': { outlineOffset: 2 } }}
      >
        <AlertTitle>
          {items.length === 1 ? 'There is 1 thing to fix' : `There are ${items.length} things to fix`}
        </AlertTitle>

        <Box component="ul" sx={{ m: 0, pl: 2.25 }}>
          {items.map((item) => (
            <li key={item.fieldId}>
              <Link
                href={`#${item.fieldId}`}
                onClick={(event) => {
                  event.preventDefault();
                  document.getElementById(item.fieldId)?.focus();
                }}
                sx={{ color: 'inherit', fontWeight: 650 }}
              >
                {item.message}
              </Link>
            </li>
          ))}
        </Box>
      </Alert>
    );
  },
);
