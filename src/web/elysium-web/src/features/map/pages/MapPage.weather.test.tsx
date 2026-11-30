import { render, screen, waitFor } from '@testing-library/react';
import { createMemoryRouter, RouterProvider } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { AppProviders } from '../../../app/AppProviders';
import { apiClient } from '../../../api/apiClient';
import { apiEndpoints } from '../../../api/apiEndpoints';
import { appRoutes } from '../../../routes/AppRouter';
import * as weatherApi from '../api/weatherApi';

vi.mock('../hooks/useUserLocation', () => ({
  useUserLocation: () => ({
    status: 'ready',
    position: { latitude: 7.29, longitude: 80.63 },
    isDeviceLocation: true,
  }),
}));

vi.mock('../components/MapCanvas', async () => {
  const actual = await vi.importActual<typeof import('../components/MapCanvas')>(
    '../components/MapCanvas',
  );
  return {
    ...actual,
    MapCanvas: ({
      riskAreas,
      showRiskOverlay,
    }: {
      riskAreas?: Array<{ level: string; hazard: string }>;
      showRiskOverlay?: boolean;
    }) => (
      <div
        data-testid="map-canvas"
        data-risk-count={showRiskOverlay === false ? 0 : (riskAreas?.length ?? 0)}
      />
    ),
  };
});

describe('MapPage weather risk', () => {
  beforeEach(() => {
    vi.spyOn(apiClient, 'get').mockImplementation(async (path) => {
      if (path === apiEndpoints.public.alerts) return [];
      if (path === apiEndpoints.public.affectedAreas) return [];
      if (String(path).startsWith(apiEndpoints.public.shelters)) {
        return { items: [], page: 1, pageSize: 10 };
      }
      if (path === apiEndpoints.notifications.me) return [];
      return [];
    });

    vi.spyOn(weatherApi, 'fetchWeatherRisk').mockResolvedValue({
      generatedAt: '2026-11-30T12:00:00Z',
      source: 'rules',
      snapshot: {
        fetchedAt: '2026-11-30T12:00:00Z',
        centerLatitude: 7.29,
        centerLongitude: 80.63,
        points: [
          {
            latitude: 7.29,
            longitude: 80.63,
            current: {
              temperatureC: 29.4,
              relativeHumidityPct: 82,
              windSpeedKmh: 14,
              windGustsKmh: 22,
              precipitationMm: 0.4,
              weatherCode: 61,
            },
            next24Hours: {
              maxPrecipitationMm: 8,
              totalPrecipitationMm: 55,
              maxWindGustsKmh: 30,
              maxPrecipitationProbabilityPct: 90,
              maxTemperatureC: 31,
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
          reason: 'Forecast rainfall of 55 mm in 24 hours.',
          advice: 'Prepare for surface flooding.',
        },
      ],
    });
  });

  it('renders weather metrics and labelled risk areas', async () => {
    const router = createMemoryRouter(appRoutes, {
      initialEntries: ['/map'],
    });

    render(
      <AppProviders>
        <RouterProvider router={router} />
      </AppProviders>,
    );

    await waitFor(
      () => {
        expect(screen.getByText(/Weather now/i)).toBeInTheDocument();
      },
      { timeout: 8_000 },
    );

    expect(await screen.findByText(/29\.4°C/)).toBeInTheDocument();
    expect(screen.getByText(/High-risk areas near you/i)).toBeInTheDocument();
    expect(screen.getByText(/High · Flood/i)).toBeInTheDocument();
    expect(screen.getByText(/source: Rule-based/i)).toBeInTheDocument();
    expect(screen.getAllByText(/High risk/i).length).toBeGreaterThan(0);
    expect(screen.getByTestId('map-canvas')).toHaveAttribute(
      'data-risk-count',
      '1',
    );
  });
});
