import { renderHook, waitFor } from '@testing-library/react';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';

import { useCountUp } from './motion';

describe('useCountUp', () => {
  beforeEach(() => {
    vi.stubGlobal(
      'matchMedia',
      vi.fn().mockImplementation((query: string) => ({
        matches: query.includes('prefers-reduced-motion'),
        media: query,
        addEventListener: vi.fn(),
        removeEventListener: vi.fn(),
        addListener: vi.fn(),
        removeListener: vi.fn(),
        dispatchEvent: vi.fn(),
      })),
    );
  });

  afterEach(() => {
    vi.unstubAllGlobals();
  });

  it('jumps to the final value when reduced motion is preferred', async () => {
    const { result } = renderHook(() => useCountUp(12));

    await waitFor(() => {
      expect(result.current).toBe(12);
    });
  });

  it('returns the target immediately when disabled', async () => {
    const { result } = renderHook(() =>
      useCountUp(8, { enabled: false }),
    );

    await waitFor(() => {
      expect(result.current).toBe(8);
    });
  });
});
