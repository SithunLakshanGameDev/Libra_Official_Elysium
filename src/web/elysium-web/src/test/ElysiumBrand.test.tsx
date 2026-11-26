import {
  render,
  screen,
} from '@testing-library/react';
import { describe, expect, it } from 'vitest';

import { ElysiumBrand } from '../components/brand/ElysiumBrand';

describe('ElysiumBrand', () => {
  it('exposes the product identity accessibly', () => {
    render(<ElysiumBrand />);

    expect(
      screen.getByLabelText(
        /elysium\. people, support, brighter tomorrows/i,
      ),
    ).toBeInTheDocument();

    expect(
      screen.getByText('Elysium'),
    ).toBeInTheDocument();

    expect(
      screen.getByText(
        /people\. support\. brighter tomorrows/i,
      ),
    ).toBeInTheDocument();
  });

  it('does not expose decorative logo paths', () => {
    const { container } = render(<ElysiumBrand />);

    expect(
      container.querySelector('svg'),
    ).toHaveAttribute('aria-hidden', 'true');
  });
});