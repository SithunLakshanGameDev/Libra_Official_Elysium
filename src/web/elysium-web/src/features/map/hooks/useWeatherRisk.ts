import { useCallback, useEffect, useRef, useState } from 'react';

import { fetchWeatherRisk, type WeatherRiskAnalysis } from '../api/weatherApi';
import { distanceKmBetween, type LatLng } from '../geo';

const REFRESH_MS = 10 * 60 * 1000;
const MOVE_THRESHOLD_KM = 2;

export type WeatherRiskStatus = 'idle' | 'loading' | 'ready' | 'error';

export interface WeatherRiskState {
  status: WeatherRiskStatus;
  data: WeatherRiskAnalysis | null;
  error: string | null;
  refresh: () => void;
}

export function useWeatherRisk(position: LatLng): WeatherRiskState {
  const [status, setStatus] = useState<WeatherRiskStatus>('idle');
  const [data, setData] = useState<WeatherRiskAnalysis | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [refreshToken, setRefreshToken] = useState(0);

  const lastFetchPosition = useRef<LatLng | null>(null);
  const visibleRef = useRef(
    typeof document === 'undefined' ? true : document.visibilityState !== 'hidden',
  );

  const refresh = useCallback(() => {
    setRefreshToken((value) => value + 1);
  }, []);

  useEffect(() => {
    const onVisibility = () => {
      visibleRef.current = document.visibilityState !== 'hidden';
      if (visibleRef.current) {
        setRefreshToken((value) => value + 1);
      }
    };

    document.addEventListener('visibilitychange', onVisibility);
    return () => document.removeEventListener('visibilitychange', onVisibility);
  }, []);

  useEffect(() => {
    let cancelled = false;
    let intervalId: ReturnType<typeof setInterval> | undefined;

    const shouldFetchForMove = () => {
      if (!lastFetchPosition.current) {
        return true;
      }

      return (
        distanceKmBetween(lastFetchPosition.current, position) >= MOVE_THRESHOLD_KM
      );
    };

    const load = async (force: boolean) => {
      if (!visibleRef.current) {
        return;
      }

      if (!force && !shouldFetchForMove() && data) {
        return;
      }

      setStatus((current) => (current === 'ready' ? 'ready' : 'loading'));
      setError(null);

      try {
        const result = await fetchWeatherRisk(position);
        if (cancelled) {
          return;
        }

        lastFetchPosition.current = position;
        setData(result);
        setStatus('ready');
      } catch (err) {
        if (cancelled) {
          return;
        }

        setStatus((current) => (current === 'ready' ? 'ready' : 'error'));
        setError(
          err instanceof Error ? err.message : 'Weather risk data is unavailable.',
        );
      }
    };

    void load(refreshToken > 0 || !data);

    intervalId = setInterval(() => {
      void load(true);
    }, REFRESH_MS);

    return () => {
      cancelled = true;
      if (intervalId) {
        clearInterval(intervalId);
      }
    };
    // Intentionally depend on rounded position so tiny GPS jitter does not spam.
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [
    position.latitude.toFixed(3),
    position.longitude.toFixed(3),
    refreshToken,
  ]);

  return { status, data, error, refresh };
}
