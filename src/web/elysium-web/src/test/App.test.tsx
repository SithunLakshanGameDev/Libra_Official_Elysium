import {
  render,
  screen,
} from '@testing-library/react';
import {
  afterEach,
  describe,
  expect,
  it,
} from 'vitest';

import App from '../app/App';

describe('Elysium application foundation', () => {
  afterEach(() => {
    window.history.pushState({}, '', '/');
  });

  it('renders the dashboard through the application providers', async () => {
    window.history.pushState({}, '', '/dashboard');

    render(<App />);

    expect(
      await screen.findByRole('heading', {
        name: /elysium frontend foundation/i,
      }),
    ).toBeInTheDocument();
  });

  it('renders the not found page for an unknown route', async () => {
    window.history.pushState({}, '', '/unknown-page');

    render(<App />);

    expect(
      await screen.findByRole('heading', {
        name: /page not found/i,
      }),
    ).toBeInTheDocument();
  });
});