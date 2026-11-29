import { useEffect, useRef, useState } from 'react';

import { themeTokens } from './tokens';

const { motion, color, shadow } = themeTokens;

/** Color / border / shadow / background, plus a short transform for press feedback. */
export const interactiveTransitionSx = {
  transition: [
    `background-color ${motion.standard}ms ${motion.easeOut}`,
    `border-color ${motion.standard}ms ${motion.easeOut}`,
    `box-shadow ${motion.deliberate}ms ${motion.easeOut}`,
    `color ${motion.standard}ms ${motion.easeOut}`,
    `opacity ${motion.standard}ms ${motion.easeOut}`,
    `filter ${motion.standard}ms ${motion.easeOut}`,
    `transform ${motion.immediate}ms ${motion.easeOut}`,
  ].join(', '),
} as const;

export const pressSx = {
  '&:active': {
    transform: 'scale(0.98)',
  },
} as const;

/** Hover: border brightens and a soft glow lifts the surface. No layout shift. */
export const cardHoverSx = {
  ...interactiveTransitionSx,

  '&:hover': {
    borderColor: `color-mix(in srgb, ${color.brand.teal} 38%, var(--glass-border))`,
    boxShadow: shadow.hover,
  },
} as const;

const entranceKeyframes = {
  '@keyframes elysium-entrance': {
    from: {
      opacity: 0,
      transform: 'translateY(8px)',
    },
    to: {
      opacity: 1,
      transform: 'none',
    },
  },
} as const;

/**
 * One-shot fade-up. Uses `backwards` fill so no transform lingers afterwards
 * (a persistent transform would re-parent fixed/sticky descendants).
 */
export function entranceSx(delayMs = 0) {
  return {
    animation: `elysium-entrance ${motion.entrance}ms ${motion.easeOut} backwards`,
    animationDelay: `${delayMs}ms`,
    ...entranceKeyframes,
  } as const;
}

/** Staggered fade-up for the direct children of a container. */
export function staggerChildrenSx(stepMs = 45, maxChildren = 8) {
  const delays: Record<string, { animationDelay: string }> = {};

  for (let index = 2; index <= maxChildren; index += 1) {
    delays[`& > *:nth-of-type(${index})`] = {
      animationDelay: `${(index - 1) * stepMs}ms`,
    };
  }

  return {
    '& > *': {
      animation: `elysium-entrance ${motion.entrance}ms ${motion.easeOut} backwards`,
    },
    ...delays,
    ...entranceKeyframes,
  } as const;
}

export function usePrefersReducedMotion(): boolean {
  const [reduced, setReduced] = useState(() => {
    if (typeof window === 'undefined' || !window.matchMedia) {
      return false;
    }

    return window.matchMedia('(prefers-reduced-motion: reduce)').matches;
  });

  useEffect(() => {
    if (typeof window === 'undefined' || !window.matchMedia) {
      return;
    }

    const media = window.matchMedia('(prefers-reduced-motion: reduce)');
    const onChange = () => setReduced(media.matches);
    media.addEventListener('change', onChange);
    return () => media.removeEventListener('change', onChange);
  }, []);

  return reduced;
}

/**
 * Integer count-up once when `target` first becomes > 0 (or when enabled).
 * Subsequent target changes update immediately without re-tweening.
 */
export function useCountUp(
  target: number,
  options: { enabled?: boolean; durationMs?: number } = {},
) {
  const { enabled = true, durationMs = motion.deliberate } = options;
  const reducedMotion = usePrefersReducedMotion();
  const [value, setValue] = useState(0);
  const animatedOnce = useRef(false);

  useEffect(() => {
    if (!enabled) {
      setValue(target);
      return;
    }

    if (reducedMotion || animatedOnce.current) {
      setValue(target);
      if (target > 0) {
        animatedOnce.current = true;
      }
      return;
    }

    if (target <= 0) {
      setValue(0);
      return;
    }

    animatedOnce.current = true;
    const start = performance.now();
    let frame = 0;

    const tick = (now: number) => {
      const progress = Math.min(1, (now - start) / durationMs);
      const eased = 1 - (1 - progress) ** 3;
      setValue(Math.round(target * eased));

      if (progress < 1) {
        frame = requestAnimationFrame(tick);
      } else {
        setValue(target);
      }
    };

    frame = requestAnimationFrame(tick);
    return () => cancelAnimationFrame(frame);
  }, [durationMs, enabled, reducedMotion, target]);

  return value;
}
