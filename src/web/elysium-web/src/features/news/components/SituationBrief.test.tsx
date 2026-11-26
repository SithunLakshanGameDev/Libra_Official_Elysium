import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { describe, expect, it } from 'vitest';

import { AppProviders } from '../../../app/AppProviders';
import { newsArticles } from '../data/newsArticles';
import { SituationBrief } from './SituationBrief';

function renderSituationBrief() {
  return render(
    <MemoryRouter>
      <AppProviders>
        <SituationBrief />
      </AppProviders>
    </MemoryRouter>,
  );
}

describe('SituationBrief', () => {
  it('separates critical alerts, operational updates and verified news', () => {
    renderSituationBrief();

    expect(
      screen.getByRole('heading', { name: /situation brief/i }),
    ).toBeInTheDocument();
    expect(screen.getByText('Critical alert')).toBeInTheDocument();
    expect(screen.getByText('Operational update')).toBeInTheDocument();
    expect(screen.getByText('Verified news')).toBeInTheDocument();
  });

  it('shows the source of every brief item', () => {
    renderSituationBrief();

    expect(screen.getByText('Source: Official authority')).toBeInTheDocument();
    expect(screen.getByText('Source: Verified partner')).toBeInTheDocument();
    expect(screen.getByText('Source: Elysium report')).toBeInTheDocument();
  });

  it('links each item to its article and shows when it was published', () => {
    renderSituationBrief();

    const links = screen.getAllByRole('link', { name: /./ });
    const first = newsArticles.find((a) => a.id === 'rainfall-warning-kandy');

    expect(links.some((l) => l.getAttribute('href') === '/news/rainfall-warning-kandy')).toBe(true);
    expect(screen.getByText(first!.publishedLabel)).toBeInTheDocument();
    expect(screen.getByRole('link', { name: /view all/i })).toHaveAttribute('href', '/news');
  });
});
