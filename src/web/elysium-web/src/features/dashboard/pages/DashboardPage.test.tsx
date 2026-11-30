import {
  render,
  screen,
} from '@testing-library/react';
import type { ReactNode } from 'react';
import { MemoryRouter } from 'react-router-dom';
import { describe, expect, it, vi } from 'vitest';

import { AppProviders } from '../../../app/AppProviders';
import { setViewportWidth } from '../../../test/setup';
import { DashboardPage } from './DashboardPage';

vi.mock('react-leaflet', () => ({
  MapContainer: ({ children }: { children?: ReactNode }) => (
    <div className="leaflet-container">{children}</div>
  ),
  TileLayer: () => null,
  Marker: ({ children }: { children?: ReactNode }) => <div>{children}</div>,
  Polygon: ({ children }: { children?: ReactNode }) => <div>{children}</div>,
  Popup: ({ children }: { children?: ReactNode }) => <div>{children}</div>,
  ZoomControl: () => null,
  useMap: () => ({
    fitBounds: () => undefined,
    flyTo: () => undefined,
    getZoom: () => 12,
  }),
}));

vi.mock('../../map/components/MarkerClusterGroup', () => ({
  MarkerClusterGroup: ({ children }: { children?: ReactNode }) => (
    <div data-testid="marker-cluster">{children}</div>
  ),
}));

function renderDashboard() {
  return render(
    <MemoryRouter>
      <AppProviders>
        <DashboardPage />
      </AppProviders>
    </MemoryRouter>,
  );
}

describe('DashboardPage', () => {
  it('renders the complete citizen dashboard regions', () => {
    renderDashboard();

    expect(
      screen.getByRole('heading', {
        name: /you are not alone/i,
      }),
    ).toBeInTheDocument();

    expect(
      screen.getByRole('heading', {
        name: /situation overview/i,
      }),
    ).toBeInTheDocument();

    expect(
      screen.getByRole('heading', {
        name: /situation brief/i,
      }),
    ).toBeInTheDocument();

    expect(
      screen.getByRole('heading', {
        name: /emergency information/i,
      }),
    ).toBeInTheDocument();

    expect(
      screen.getByRole('heading', {
        name: /recent updates/i,
      }),
    ).toBeInTheDocument();
  });

  it('keeps the context content in a semantic aside', () => {
    renderDashboard();

    expect(
      screen.getByRole('complementary', {
        name: /situation and support/i,
      }),
    ).toBeInTheDocument();
  });

  it('shows an interactive situation map with category filters', () => {
    renderDashboard();

    expect(
      screen.getByRole('region', {
        name: /interactive situation map/i,
      }),
    ).toBeInTheDocument();

    expect(
      document.querySelector('.leaflet-container'),
    ).toBeInTheDocument();

    expect(
      screen.getByRole('group', {
        name: /map category filters/i,
      }),
    ).toBeInTheDocument();

    expect(
      screen.getByRole('button', {
        name: /shelters/i,
      }),
    ).toBeInTheDocument();

    expect(
      screen.getByRole('button', {
        name: /requests/i,
      }),
    ).toBeInTheDocument();

    expect(
      screen.getByLabelText(/search map markers/i),
    ).toBeInTheDocument();
  });

  it('keeps map and situation brief reachable on mobile and tablet viewports', () => {
    for (const width of [320, 768, 1024, 1440]) {
      setViewportWidth(width);
      const { unmount } = renderDashboard();

      expect(
        screen.getByRole('heading', { name: /situation brief/i }),
      ).toBeInTheDocument();
      expect(
        screen.getByRole('group', { name: /situation brief filters/i }),
      ).toBeInTheDocument();
      expect(
        screen.getByRole('region', {
          name: /interactive situation map/i,
        }),
      ).toBeInTheDocument();
      expect(
        screen.getByRole('group', { name: /map category filters/i }),
      ).toBeInTheDocument();

      unmount();
    }
  });
});
