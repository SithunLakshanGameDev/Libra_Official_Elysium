import { render, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it } from 'vitest';

import { AppProviders } from '../../../app/AppProviders';
import { newsArticles } from '../data/newsArticles';
import { resetBriefReadStore } from '../state/briefReadStore';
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
  beforeEach(() => {
    resetBriefReadStore();
  });

  it('separates critical, operational and verified notices', () => {
    renderSituationBrief();

    expect(
      screen.getByRole('heading', { name: /situation brief/i }),
    ).toBeInTheDocument();

    const filters = screen.getByRole('group', {
      name: /situation brief filters/i,
    });
    expect(within(filters).getByRole('button', { name: /critical/i })).toBeInTheDocument();
    expect(within(filters).getByRole('button', { name: /operational/i })).toBeInTheDocument();
    expect(within(filters).getByRole('button', { name: /verified/i })).toBeInTheDocument();

    expect(screen.getAllByText('Critical').length).toBeGreaterThan(0);
    expect(screen.getAllByText('Operational').length).toBeGreaterThan(0);
    expect(screen.getAllByText('Verified').length).toBeGreaterThan(0);
  });

  it('shows the source of every brief item', () => {
    renderSituationBrief();

    expect(screen.getAllByText(/Source: Official authority/).length).toBeGreaterThan(0);
    expect(screen.getAllByText(/Source: Verified partner/).length).toBeGreaterThan(0);
    expect(screen.getAllByText(/Source: Elysium report/).length).toBeGreaterThan(0);
  });

  it('links items to article details and keeps View All', () => {
    renderSituationBrief();

    const first = newsArticles.find((a) => a.id === 'rainfall-warning-kandy');
    expect(first).toBeTruthy();

    const detailLinks = screen.getAllByRole('link', { name: /view details/i });
    expect(detailLinks[0]).toHaveAttribute(
      'href',
      '/news/rainfall-warning-kandy',
    );
    expect(
      detailLinks.some(
        (link) => link.getAttribute('href') === '/news/rainfall-warning-kandy',
      ),
    ).toBe(true);

    expect(screen.getByText(first!.publishedLabel)).toBeInTheDocument();
    expect(screen.getByRole('link', { name: /view all/i })).toHaveAttribute(
      'href',
      '/news',
    );
  });

  it('filters the feed by severity kind', async () => {
    const user = userEvent.setup();
    renderSituationBrief();

    await user.click(
      screen.getByRole('button', { name: /^critical/i }),
    );

    expect(
      screen.getByRole('heading', {
        name: /heavy rainfall warning for kandy district/i,
      }),
    ).toBeInTheDocument();
    expect(
      screen.queryByRole('heading', {
        name: /temporary shelter opened at kandy central college/i,
      }),
    ).not.toBeInTheDocument();

    await user.click(
      screen.getByRole('button', { name: /^operational/i }),
    );

    expect(
      screen.getByRole('heading', {
        name: /temporary shelter opened at kandy central college/i,
      }),
    ).toBeInTheDocument();
    expect(
      screen.queryByRole('heading', {
        name: /heavy rainfall warning for kandy district/i,
      }),
    ).not.toBeInTheDocument();
  });

  it('expands the summary and clears the unread indicator', async () => {
    const user = userEvent.setup();
    renderSituationBrief();

    const unreadMarkers = screen.getAllByLabelText(/unread notice/i);
    expect(unreadMarkers.length).toBeGreaterThan(0);

    const showMore = screen.getAllByRole('button', { name: /show more/i })[0];
    await user.click(showMore);

    expect(
      screen.getByRole('button', { name: /show less/i }),
    ).toBeInTheDocument();

    expect(unreadMarkers[0]).not.toBeInTheDocument();
  });

  it('excludes withdrawn notices from the brief', () => {
    renderSituationBrief();

    expect(
      screen.queryByRole('heading', {
        name: /shuttle to katugastota paused/i,
      }),
    ).not.toBeInTheDocument();
  });
});
