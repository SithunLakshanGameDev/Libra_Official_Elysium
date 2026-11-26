import { useState } from 'react';

import { VisibilityOffOutlined, VisibilityOutlined, LockOutlined } from '@mui/icons-material';
import { IconButton, InputAdornment, TextField } from '@mui/material';
import type { TextFieldProps } from '@mui/material';

type PasswordFieldProps = Omit<TextFieldProps, 'type' | 'slotProps'> & {
  autoComplete: 'current-password' | 'new-password';
  describedBy?: string;
  htmlInputProps?: Record<string, unknown>;
  helperSlotProps?: Record<string, unknown>;
};

/** A password input with a labelled show/hide button. The label is always visible above the field. */
export function PasswordField({
  describedBy,
  htmlInputProps,
  helperSlotProps,
  autoComplete,
  ...rest
}: PasswordFieldProps) {
  const [visible, setVisible] = useState(false);

  return (
    <TextField
      {...rest}
      type={visible ? 'text' : 'password'}
      autoComplete={autoComplete}
      slotProps={{
        htmlInput: {
          ...htmlInputProps,
          'aria-describedby': describedBy,
          autoCapitalize: 'none',
          spellCheck: false,
        },
        formHelperText: helperSlotProps,
        input: {
          startAdornment: (
            <InputAdornment position="start">
              <LockOutlined aria-hidden="true" fontSize="small" />
            </InputAdornment>
          ),
          endAdornment: (
            <InputAdornment position="end">
              <IconButton
                type="button"
                edge="end"
                onClick={() => setVisible((current) => !current)}
                aria-label={visible ? 'Hide password' : 'Show password'}
                aria-pressed={visible}
                sx={{ width: 44, height: 44 }}
              >
                {visible ? <VisibilityOffOutlined /> : <VisibilityOutlined />}
              </IconButton>
            </InputAdornment>
          ),
        },
      }}
    />
  );
}
