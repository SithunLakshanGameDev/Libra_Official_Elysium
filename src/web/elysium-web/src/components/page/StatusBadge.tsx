import { Chip, type ChipProps } from '@mui/material';

export type StatusTone =
  | 'critical'
  | 'warning'
  | 'operational'
  | 'verified'
  | 'info'
  | 'neutral';

const toneStyles: Record<
  StatusTone,
  { color: string; backgroundColor: string; borderColor: string }
> = {
  critical: {
    color: 'var(--tone-red-fg)',
    backgroundColor: 'var(--tone-red-bg)',
    borderColor: 'var(--danger-border)',
  },
  warning: {
    color: 'var(--tone-gold-fg)',
    backgroundColor: 'var(--tone-gold-bg)',
    borderColor: 'var(--warning)',
  },
  operational: {
    color: 'var(--tone-teal-fg)',
    backgroundColor: 'var(--tone-teal-bg)',
    borderColor: 'var(--tone-teal-solid)',
  },
  verified: {
    color: 'var(--tone-blue-fg)',
    backgroundColor: 'var(--tone-blue-bg)',
    borderColor: 'var(--tone-blue-solid)',
  },
  info: {
    color: 'var(--text-primary)',
    backgroundColor: 'var(--tone-periwinkle-bg)',
    borderColor: 'var(--information)',
  },
  neutral: {
    color: 'var(--tone-slate-fg)',
    backgroundColor: 'var(--tone-slate-bg)',
    borderColor: 'var(--tone-slate-solid)',
  },
};

interface StatusBadgeProps {
  label: string;
  tone?: StatusTone;
  size?: ChipProps['size'];
}

export function StatusBadge({
  label,
  tone = 'neutral',
  size = 'small',
}: StatusBadgeProps) {
  const style = toneStyles[tone];

  return (
    <Chip
      size={size}
      label={label}
      sx={{
        height: size === 'small' ? 24 : 28,
        fontWeight: 650,
        fontSize: '0.72rem',
        border: `1px solid ${style.borderColor}`,
        color: style.color,
        backgroundColor: style.backgroundColor,
        '& .MuiChip-label': { px: 1 },
      }}
    />
  );
}