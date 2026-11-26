import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';

import { PageLayout } from './PageLayout';

describe('PageLayout', () => {
  it('renders the rail as a named complementary landmark', () => {
    render(
      <PageLayout rail={<p>Rail content</p>} railLabel="Helpful links">
        <p>Main content</p>
      </PageLayout>,
    );

    expect(
      screen.getByRole('complementary', { name: 'Helpful links' }),
    ).toHaveTextContent('Rail content');
  });

  it('renders no complementary landmark without a rail', () => {
    render(
      <PageLayout>
        <p>Main content</p>
      </PageLayout>,
    );

    expect(screen.queryByRole('complementary')).not.toBeInTheDocument();
  });
});
