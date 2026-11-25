import { useEffect, useRef, useState } from 'react';

import { themeTokens } from './tokens';

const { motion, color, shadow } = themeTokens;

/** Color / border / shadow / background — no scaling. */
export const interactiveTransitionSx = {
  transition: [
    `background-color ${motion.standard}ms ${motion.easeInOut}`,
    `border-color ${motion.standard}ms ${motion.easeInOut}`,
    `box-shadow ${motion.standard}ms ${motion.easeOut}`,
    `color ${motion.standard}ms ${motion.easeInOut}`,
    `opacity ${motion.standard}ms ${motion.easeInOut}`,
    `filter ${motion.standard}ms ${motion.easeInOut}`,
  ].join(', '),
} as const;

/** Hover elevation without layout shift or scale. */
export const cardHoverSx = {
  ...interactiveTransitionSx,

  '&:hover': {
    borderColor: color.line.strong,
    backgroundColor: color.surface.primary,
    boxShadow: shadow.interactive,
  },
} as const;

/**
 * One-shot entrance. Global prefers-reduced-motion in createAppTheme
 * collapses duration to near-zero.
 */
export function entranceSx(delayMs = 0) {
  return {
    animation: `elysium-entrance ${motion.standard}ms ${motion.easeOut} both`,
    animationDelay: `${delayMs}ms`,

    '@keyframes elysium-entrance': {
      from: {
        opacity: 0,
        transform: 'translateY(6px)',
      },
      to: {
        opacity: 1,
        transform: 'translateY(0)',
      },
    },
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
