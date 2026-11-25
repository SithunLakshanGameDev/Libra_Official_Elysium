import { useId } from 'react';
import type { ReactNode } from 'react';

import { Box, ButtonBase, Tab, Tabs } from '@mui/material';

import { themeTokens } from '../../theme/tokens';

export interface ControlOption<T extends string> {
  value: T;
  label: string;
  count?: number;
  icon?: ReactNode;
}

const pillBase = {
  display: 'inline-flex',
  alignItems: 'center',
  gap: 0.75,
  minHeight: 36,
  px: 1.75,
  borderRadius: themeTokens.radius.control,
  fontSize: '0.82rem',
  fontWeight: 600,
  whiteSpace: 'nowrap',
  transition: [
    `background-color ${themeTokens.motion.standard}ms ${themeTokens.motion.easeInOut}`,
    `color ${themeTokens.motion.standard}ms ${themeTokens.motion.easeInOut}`,
    `border-color ${themeTokens.motion.standard}ms ${themeTokens.motion.easeInOut}`,
  ].join(', '),
} as const;

const pillIdle = {
  color: themeTokens.color.ink[700],
  backgroundColor: 'var(--text-inverse)',
  border: `1px solid ${themeTokens.color.line.default}`,

  '&:hover': {
    backgroundColor: themeTokens.color.canvas.cool,
    borderColor: themeTokens.color.line.strong,
  },
} as const;

const pillActive = {
  color: 'var(--text-inverse)',
  backgroundColor: themeTokens.color.brand.navy,
  border: `1px solid ${themeTokens.color.brand.navy}`,
} as const;

function CountBadge({
  count,
  active,
}: {
  count: number;
  active: boolean;
}) {
  return (
    <Box
      component="span"
      sx={{
        minWidth: 20,
        px: 0.6,
        borderRadius: themeTokens.radius.pill,
        fontSize: '0.7rem',
        fontWeight: 700,
        lineHeight: '18px',
        textAlign: 'center',
        color: active ? themeTokens.color.brand.navy : themeTokens.color.ink[700],
        backgroundColor: active
          ? 'var(--text-inverse)'
          : themeTokens.color.canvas.cool,
      }}
    >
      {count}
    </Box>
  );
}

interface PillTabsProps<T extends string> {
  value: T;
  onChange: (value: T) => void;
  options: ControlOption<T>[];
  ariaLabel: string;
  /** Used to link each tab to the element that has `id={`${idPrefix}-panel`}`. */
  idPrefix: string;
}

/** Tab strip (arrow-key navigable) styled as the pill row from the concept art. */
export function PillTabs<T extends string>({
  value,
  onChange,
  options,
  ariaLabel,
  idPrefix,
}: PillTabsProps<T>) {
  return (
    <Tabs
      value={value}
      onChange={(_, next: T) => onChange(next)}
      aria-label={ariaLabel}
      variant="scrollable"
      scrollButtons={false}
      slotProps={{ indicator: { sx: { display: 'none' } } }}
      sx={{
        minHeight: 0,
        '& .MuiTabs-flexContainer': { gap: 1 },
      }}
    >
      {options.map((option) => {
        const active = option.value === value;

        return (
          <Tab
            key={option.value}
            value={option.value}
            id={`${idPrefix}-tab-${option.value}`}
            aria-controls={`${idPrefix}-panel`}
            disableRipple
            label={
              <>
                {option.icon}
                {option.label}
                {option.count !== undefined && (
                  <CountBadge count={option.count} active={active} />
                )}
              </>
            }
            sx={{
              ...pillBase,
              ...(active ? pillActive : pillIdle),
              flexDirection: 'row',
              minHeight: 36,
              minWidth: 0,
              textTransform: 'none',
              opacity: 1,

              '&.Mui-selected': {
                color: 'var(--text-inverse)',
              },
            }}
          />
        );
      })}
    </Tabs>
  );
}

interface FilterChipsProps<T extends string> {
  value: T;
  onChange: (value: T) => void;
  options: ControlOption<T>[];
  ariaLabel: string;
}

/** Single-choice filter chips (not tabs: they change what a list shows, not which panel). */
export function FilterChips<T extends string>({
  value,
  onChange,
  options,
  ariaLabel,
}: FilterChipsProps<T>) {
  const groupId = useId();

  return (
    <Box
      role="group"
      aria-label={ariaLabel}
      id={groupId}
      sx={{
        display: 'flex',
        flexWrap: 'wrap',
        gap: 1,
      }}
    >
      {options.map((option) => {
        const active = option.value === value;

        return (
          <ButtonBase
            key={option.value}
            type="button"
            aria-pressed={active}
            onClick={() => onChange(option.value)}
            sx={{
              ...pillBase,
              ...(active ? pillActive : pillIdle),
              minHeight: 44,

              '&:focus-visible': {
                outline: `2px solid ${themeTokens.color.focus}`,
                outlineOffset: 2,
              },

              '& svg': { fontSize: 17 },
            }}
          >
            {option.icon}
            {option.label}
            {option.count !== undefined && (
              <CountBadge count={option.count} active={active} />
            )}
          </ButtonBase>
        );
      })}
    </Box>
  );
}
