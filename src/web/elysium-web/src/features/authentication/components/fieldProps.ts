import type { FieldError, UseFormRegisterReturn } from 'react-hook-form';

/**
 * React Hook Form hands back a `ref`; Material UI's TextField needs it on the
 * inner input (`inputRef`), not on the wrapper. Also wires the error to the
 * field so it is announced and not shown by colour alone.
 */
export function muiField(
  registration: UseFormRegisterReturn,
  error: FieldError | undefined,
  id: string,
) {
  const { ref, ...rest } = registration;

  return {
    ...rest,
    id,
    inputRef: ref,
    error: Boolean(error),
    helperText: error?.message,
    slotProps: {
      htmlInput: {
        'aria-invalid': Boolean(error),
      },
      formHelperText: {
        id: `${id}-error`,
      },
    },
  } as const;
}
