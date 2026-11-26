import {
  render,
  screen,
} from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { describe, expect, it } from 'vitest';

import { AppProviders } from '../../../app/AppProviders';
import { DashboardPage } from './DashboardPage';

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
        name: /your support/i,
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

  it('uses the lightweight map preview instead of a live map', () => {
    renderDashboard();

    expect(
      screen.getByLabelText(
        /sample preview of shelters/i,
      ),
    ).toBeInTheDocument();

    expect(
      document.querySelector('.leaflet-container'),
    ).not.toBeInTheDocument();
  });
});