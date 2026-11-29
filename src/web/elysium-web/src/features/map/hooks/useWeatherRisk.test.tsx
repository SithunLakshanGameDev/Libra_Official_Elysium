import { act, renderHook, waitFor } from '@testing-library/react';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';

import * as weatherApi from '../api/weatherApi';
import type { WeatherRiskAnalysis } from '../api/weatherApi';
import { useWeatherRisk } from './useWeatherRisk';

const sample: WeatherRiskAnalysis = {
  generatedAt: '2026-11-30T00:00:00Z',
  source: 'rules',
  snapshot: {
    fetchedAt: '2026-11-30T00:00:00Z',
    centerLatitude: 7.29,
    centerLongitude: 80.63,
    points: [
      {
        latitude: 7.29,
        longitude: 80.63,
        current: {
          temperatureC: 28,
          relativeHumidityPct: 80,
          windSpeedKmh: 12,
          windGustsKmh: 20,
          precipitationMm: 1,
          weatherCode: 61,
        },
        next24Hours: {
          maxPrecipitationMm: 5,
          totalPrecipitationMm: 20,
          maxWindGustsKmh: 25,
          maxPrecipitationProbabilityPct: 70,
          maxTemperatureC: 30,
        },
      },
    ],
  },
  areas: [
    {
      latitude: 7.3,
      longitude: 80.64,
      radiusMeters: 5000,
      level: 'high',
      hazard: 'flood',
      reason: 'Heavy rain',
      advice: 'Move to higher ground',
    },
  ],
};

describe('useWeatherRisk', () => {
  beforeEach(() => {
    vi.useFakeTimers({ shouldAdvanceTime: true });
  });

  afterEach(() => {
    vi.useRealTimers();
    vi.restoreAllMocks();
  });

  it('loads risk analysis for the current position', async () => {
    const fetchSpy = vi
      .spyOn(weatherApi, 'fetchWeatherRisk')
      .mockResolvedValue(sample);

    const { result } = renderHook(() =>
      useWeatherRisk({ latitude: 7.29, longitude: 80.63 }),
    );

    await waitFor(() => expect(result.current.status).toBe('ready'));
    expect(fetchSpy).toHaveBeenCalled();
    expect(result.current.data?.areas[0]?.hazard).toBe('flood');
  });

  it('refetches when refresh is called', async () => {
    const fetchSpy = vi
      .spyOn(weatherApi, 'fetchWeatherRisk')
      .mockResolvedValue(sample);

    const { result } = renderHook(() =>
      useWeatherRisk({ latitude: 7.29, longitude: 80.63 }),
    );

    await waitFor(() => expect(result.current.status).toBe('ready'));
    const calls = fetchSpy.mock.calls.length;

    act(() => {
      result.current.refresh();
    });

    await waitFor(() => expect(fetchSpy.mock.calls.length).toBeGreaterThan(calls));
  });

  it('refetches when the user moves more than 2 km', async () => {
    const fetchSpy = vi
      .spyOn(weatherApi, 'fetchWeatherRisk')
      .mockResolvedValue(sample);

    const { result, rerender } = renderHook(
      ({ position }) => useWeatherRisk(position),
      {
        initialProps: {
          position: { latitude: 7.29, longitude: 80.63 },
        },
      },
    );

    await waitFor(() => expect(result.current.status).toBe('ready'));
    const calls = fetchSpy.mock.calls.length;

    rerender({
      position: { latitude: 7.35, longitude: 80.7 },
    });

    await waitFor(() => expect(fetchSpy.mock.calls.length).toBeGreaterThan(calls));
  });
});
