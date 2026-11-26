import { fireEvent, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';

import { ApiError } from '../../api/apiError';
import {
  deferred,
  fakeIdentity,
  citizenUser,
  renderApp,
  tokenFor,
} from '../../test/authTestUtils';
import { mockAccounts } from './api/mockIdentityService';

const citizen = mockAccounts.citizen;
const typed = userEvent.setup();

async function fillLogin(identifier: string, password: string) {
  if (identifier) await typed.type(screen.getByLabelText('Email address'), identifier);
  if (password) await typed.type(screen.getByLabelText('Password'), password);
}

describe('Login', () => {
  it('validates the email or identifier and the password', async () => {
    renderApp('/login');

    await screen.findByRole('heading', { level: 1, name: /welcome back/i });
    await typed.click(screen.getByRole('button', { name: 'Sign in' }));

    const summary = await screen.findByRole('alert');
    expect(within(summary).getByText(/2 things to fix/i)).toBeInTheDocument();
    expect(within(summary).getByRole('link', { name: /enter your email address/i })).toBeInTheDocument();
    expect(within(summary).getByRole('link', { name: /enter your password/i })).toBeInTheDocument();
    expect(screen.getByLabelText('Email address')).toHaveAttribute('aria-invalid', 'true');
  });

  it('rejects something that looks like an email but is not one', async () => {
    renderApp('/login');

    await screen.findByRole('heading', { level: 1, name: /welcome back/i });
    await fillLogin('not-an-email@', 'whatever');
    await typed.click(screen.getByRole('button', { name: 'Sign in' }));

    expect(await screen.findByText(/enter a valid email address/i, { selector: 'a' })).toBeInTheDocument();
  });

  it('moves focus to a field when its error is chosen in the summary', async () => {
    renderApp('/login');

    await screen.findByRole('heading', { level: 1, name: /welcome back/i });
    await typed.click(screen.getByRole('button', { name: 'Sign in' }));
    await typed.click(await screen.findByRole('link', { name: /enter your password/i }));

    expect(screen.getByLabelText('Password')).toHaveFocus();
  });

  it('has a labelled show/hide password button', async () => {
    renderApp('/login');

    await screen.findByRole('heading', { level: 1, name: /welcome back/i });

    const password = screen.getByLabelText('Password');
    expect(password).toHaveAttribute('type', 'password');

    await typed.click(screen.getByRole('button', { name: 'Show password' }));

    expect(password).toHaveAttribute('type', 'text');
    expect(screen.getByRole('button', { name: 'Hide password' })).toBeInTheDocument();
  });

  it('disables the form and announces progress while signing in', async () => {
    const gate = deferred<ReturnType<typeof tokenFor>>();
    renderApp('/login', fakeIdentity({ login: vi.fn().mockReturnValue(gate.promise) }));

    await screen.findByRole('heading', { level: 1, name: /welcome back/i });
    await fillLogin('citizen@example.test', 'Secret#1234');
    await typed.click(screen.getByRole('button', { name: 'Sign in' }));

    const busy = await screen.findByRole('button', { name: /signing in/i });
    expect(busy).toBeDisabled();
    expect(screen.getByLabelText('Email address')).toBeDisabled();
    expect(screen.getByText('Signing in, please wait.')).toBeInTheDocument();

    gate.resolve(tokenFor(citizenUser));
  });

  it('returns to a valid internal route after signing in', async () => {
    const router = renderApp('/login?returnTo=%2Fsettings%2Fprofile');

    await screen.findByRole('heading', { level: 1, name: /welcome back/i });
    await fillLogin(citizen.user.email!, citizen.password);
    await typed.click(screen.getByRole('button', { name: 'Sign in' }));

    await waitFor(() => expect(router.state.location.pathname).toBe('/settings/profile'));
  });

  it.each([
    'https://evil.example/phish',
    '//evil.example',
    '/\\evil.example',
    'javascript:alert(1)',
  ])('refuses the external return address %s', async (address) => {
    const router = renderApp(`/login?returnTo=${encodeURIComponent(address)}`);

    await screen.findByRole('heading', { level: 1, name: /welcome back/i });
    await fillLogin(citizen.user.email!, citizen.password);
    await typed.click(screen.getByRole('button', { name: 'Sign in' }));

    await waitFor(() => expect(router.state.location.pathname).toBe('/dashboard'));
    expect(router.state.location.search).toBe('');
  });

  it('goes to the primary workspace when there is no return route', async () => {
    const router = renderApp('/login');

    await screen.findByRole('heading', { level: 1, name: /welcome back/i });
    await fillLogin(mockAccounts.coordinator.user.email!, mockAccounts.coordinator.password);
    await typed.click(screen.getByRole('button', { name: 'Sign in' }));

    await waitFor(() => expect(router.state.location.pathname).toBe('/coordination'));
  });

  it('gives the same safe message for a wrong password and an unknown account', async () => {
    renderApp('/login');
    await screen.findByRole('heading', { level: 1, name: /welcome back/i });

    await fillLogin(citizen.user.email!, 'Wrong#Password1');
    await typed.click(screen.getByRole('button', { name: 'Sign in' }));
    const wrongPassword = (await screen.findByText(/not correct/i)).textContent;

    await typed.clear(screen.getByLabelText('Email address'));
    await typed.type(screen.getByLabelText('Email address'), 'nobody@example.test');
    await typed.click(screen.getByRole('button', { name: 'Sign in' }));
    await waitFor(() => expect(screen.getByText(/not correct/i).textContent).toBe(wrongPassword));

    // Never repeats what was typed, and never says which part was wrong.
    expect(wrongPassword).not.toMatch(/nobody@example\.test|Wrong#Password1/);
    expect(wrongPassword).not.toMatch(/no account|not registered|unknown/i);
  });

  it('shows retry guidance, not internal rules, when there are too many attempts', async () => {
    const tooMany = new ApiError({ status: 429, problem: { title: 'Too many', status: 429 } });
    renderApp('/login', fakeIdentity({ login: vi.fn().mockRejectedValue(tooMany) }));

    await screen.findByRole('heading', { level: 1, name: /welcome back/i });
    await fillLogin('a@example.test', 'Secret#1234');
    await typed.click(screen.getByRole('button', { name: 'Sign in' }));

    const alert = await screen.findByRole('alert');
    expect(alert).toHaveTextContent(/too many attempts/i);
    expect(alert).toHaveTextContent(/wait/i);
    expect(alert).not.toHaveTextContent(/\d+ attempts|minutes|locked after/i);
  });

  it('offers support, and no retry loop, for a locked account', async () => {
    renderApp('/login');

    await screen.findByRole('heading', { level: 1, name: /welcome back/i });
    await fillLogin(mockAccounts.locked.user.email!, mockAccounts.locked.password);
    await typed.click(screen.getByRole('button', { name: 'Sign in' }));

    const alert = await screen.findByRole('alert');
    expect(alert).toHaveTextContent(/cannot be used right now/i);
    expect(within(alert).getByRole('link', { name: /contact support/i })).toBeInTheDocument();
  });

  it('links to account creation, recovery and home', async () => {
    renderApp('/login');

    await screen.findByRole('heading', { level: 1, name: /welcome back/i });

    expect(screen.getByRole('link', { name: /create an account/i })).toHaveAttribute('href', '/signup');
    expect(screen.getByRole('link', { name: /forgot password/i })).toHaveAttribute('href', '/forgot-password');
    expect(screen.getByRole('link', { name: /back to home/i })).toHaveAttribute('href', '/dashboard');
    // Sign-in pages have no application sidebar.
    expect(screen.queryByRole('navigation', { name: /primary navigation/i })).not.toBeInTheDocument();
  });
});

describe('Signup', () => {
  async function openSignup(service = fakeIdentity()) {
    renderApp('/signup', service);
    await screen.findByRole('heading', { level: 1, name: /create your account/i });

    return service;
  }

  async function fillSignup(values: { name?: string; email?: string; password?: string; confirm?: string; terms?: boolean }) {
    if (values.name) await typed.type(screen.getByLabelText('Display name'), values.name);
    if (values.email) await typed.type(screen.getByLabelText('Email address'), values.email);
    if (values.password) await typed.type(screen.getByLabelText('Password'), values.password);
    if (values.confirm) await typed.type(screen.getByLabelText('Confirm password'), values.confirm);
    if (values.terms) await typed.click(screen.getByRole('checkbox', { name: /terms and privacy/i }));
  }

  it('states that public registration creates a citizen account', async () => {
    await openSignup();

    expect(
      screen.getByText('Public registration creates a citizen account. Staff access is managed by invitation.'),
    ).toBeInTheDocument();
  });

  it('contains no role, permission or staff selector', async () => {
    await openSignup();

    expect(screen.queryByRole('combobox')).not.toBeInTheDocument();
    expect(screen.queryByRole('radio')).not.toBeInTheDocument();
    expect(screen.queryByRole('listbox')).not.toBeInTheDocument();
    expect(screen.queryByLabelText(/role|permission|staff|coordinator|administrator|crisis|area/i)).not.toBeInTheDocument();
  });

  it('validates display name, email, password, confirmation and terms', async () => {
    await openSignup();
    await typed.click(screen.getByRole('button', { name: 'Create account' }));

    const summary = await screen.findByRole('alert');
    expect(within(summary).getByRole('link', { name: /enter the name/i })).toBeInTheDocument();
    expect(within(summary).getByRole('link', { name: /enter your email/i })).toBeInTheDocument();
    expect(within(summary).getByRole('link', { name: /create a password/i })).toBeInTheDocument();
    expect(within(summary).getByRole('link', { name: /type your password again/i })).toBeInTheDocument();
    expect(within(summary).getByRole('link', { name: /agree to the terms/i })).toBeInTheDocument();
  });

  it('rejects an invalid email address', async () => {
    await openSignup();
    await fillSignup({ name: 'Sam Rivera', email: 'sam@', password: 'Strong#Pass12', confirm: 'Strong#Pass12', terms: true });
    await typed.click(screen.getByRole('button', { name: 'Create account' }));

    expect(await screen.findByText(/enter a valid email address/i, { selector: 'a' })).toBeInTheDocument();
  });

  it('requires the two passwords to match', async () => {
    await openSignup();
    await fillSignup({ name: 'Sam Rivera', email: 'sam@example.test', password: 'Strong#Pass12', confirm: 'Different#Pass12', terms: true });
    await typed.click(screen.getByRole('button', { name: 'Create account' }));

    expect(await screen.findByText(/passwords do not match/i, { selector: 'a' })).toBeInTheDocument();
  });

  it('requires the terms to be accepted', async () => {
    const service = await openSignup();
    await fillSignup({ name: 'Sam Rivera', email: 'sam@example.test', password: 'Strong#Pass12', confirm: 'Strong#Pass12' });
    await typed.click(screen.getByRole('button', { name: 'Create account' }));

    expect(await screen.findByText(/agree to the terms/i, { selector: 'a' })).toBeInTheDocument();
    expect(service.signup).not.toHaveBeenCalled();
  });

  it('updates the password requirements as the person types, in words', async () => {
    await openSignup();

    const rules = screen.getByText('Your password needs:').parentElement as HTMLElement;
    expect(within(rules).getAllByText(/\(not met yet\)/i)).toHaveLength(3);

    await typed.type(screen.getByLabelText('Password'), 'Strong#Pass12');

    await waitFor(() => expect(within(rules).getAllByText(/\(met\)/i)).toHaveLength(3));
    expect(within(rules).queryByText(/not met yet/i)).not.toBeInTheDocument();
  });

  it('shows the verification-pending result only after the account is created', async () => {
    const gate = deferred<{ userId: string; requiresEmailVerification: boolean }>();
    const service = fakeIdentity({ signup: vi.fn().mockReturnValue(gate.promise) });
    await openSignup(service);
    await fillSignup({ name: 'Sam Rivera', email: 'sam@example.test', password: 'Strong#Pass12', confirm: 'Strong#Pass12', terms: true });
    await typed.click(screen.getByRole('button', { name: 'Create account' }));

    // Nothing is claimed while the request is still running.
    expect(await screen.findByRole('button', { name: /creating account/i })).toBeDisabled();
    expect(screen.queryByText(/check your email/i)).not.toBeInTheDocument();

    gate.resolve({ userId: 'u-1', requiresEmailVerification: true });

    expect(await screen.findByRole('heading', { name: /check your email/i })).toBeInTheDocument();
    expect(service.signup).toHaveBeenCalledWith({
      displayName: 'Sam Rivera',
      email: 'sam@example.test',
      password: 'Strong#Pass12',
      acceptedTerms: true,
    });
    expect(screen.getByRole('link', { name: /go to sign in/i })).toHaveAttribute('href', '/login');
  });

  it('keeps what was typed and shows a neutral message when the account cannot be created', async () => {
    const conflict = new ApiError({ status: 409, problem: { title: 'Conflict', status: 409 } });
    await openSignup(fakeIdentity({ signup: vi.fn().mockRejectedValue(conflict) }));
    await fillSignup({ name: 'Sam Rivera', email: 'sam@example.test', password: 'Strong#Pass12', confirm: 'Strong#Pass12', terms: true });
    await typed.click(screen.getByRole('button', { name: 'Create account' }));

    const alert = await screen.findByText(/could not create an account with those details/i);
    expect(alert.textContent).not.toMatch(/already (exists|registered|taken)/i);
    expect(screen.getByLabelText('Display name')).toHaveValue('Sam Rivera');
    expect(screen.getByLabelText('Email address')).toHaveValue('sam@example.test');
  });

  it('only ever sends the fields a citizen account needs', async () => {
    const service = await openSignup();
    await fillSignup({ name: 'Sam Rivera', email: 'sam@example.test', password: 'Strong#Pass12', confirm: 'Strong#Pass12', terms: true });
    await typed.click(screen.getByRole('button', { name: 'Create account' }));

    await screen.findByRole('heading', { name: /check your email/i });

    const sent = (service.signup as ReturnType<typeof vi.fn>).mock.calls[0][0];
    expect(Object.keys(sent).sort()).toEqual(['acceptedTerms', 'displayName', 'email', 'password']);
  });
});

describe('Password recovery', () => {
  it('validates the email address', async () => {
    renderApp('/forgot-password');

    await screen.findByRole('heading', { level: 1, name: /reset your password/i });
    await typed.click(screen.getByRole('button', { name: 'Send reset link' }));

    expect(await screen.findByRole('alert')).toHaveTextContent(/enter your email address/i);
  });

  it('shows the same neutral message whether or not an account exists', async () => {
    renderApp('/forgot-password');
    await screen.findByRole('heading', { level: 1, name: /reset your password/i });

    await typed.type(screen.getByLabelText('Email address'), citizen.user.email!);
    await typed.click(screen.getByRole('button', { name: 'Send reset link' }));
    const existing = (await screen.findByText(/if an account matches/i)).textContent;
    expect(existing).toBe('If an account matches this address, reset instructions will be sent.');
  });

  it('gives the identical result for an address that has no account', async () => {
    renderApp('/forgot-password');
    await screen.findByRole('heading', { level: 1, name: /reset your password/i });

    await typed.type(screen.getByLabelText('Email address'), 'nobody-here@example.test');
    await typed.click(screen.getByRole('button', { name: 'Send reset link' }));

    expect((await screen.findByText(/if an account matches/i)).textContent).toBe(
      'If an account matches this address, reset instructions will be sent.',
    );
    expect(screen.getByRole('heading', { name: /check your inbox/i })).toBeInTheDocument();
  });

  it('stays neutral even if the service answers "not found"', async () => {
    const notFound = new ApiError({ status: 404, problem: { title: 'Not found', status: 404 } });
    renderApp('/forgot-password', fakeIdentity({ requestPasswordReset: vi.fn().mockRejectedValue(notFound) }));
    await screen.findByRole('heading', { level: 1, name: /reset your password/i });

    await typed.type(screen.getByLabelText('Email address'), 'someone@example.test');
    await typed.click(screen.getByRole('button', { name: 'Send reset link' }));

    expect(await screen.findByText(/if an account matches/i)).toBeInTheDocument();
    expect(screen.queryByText(/not found|no account/i)).not.toBeInTheDocument();
  });

  it('does not claim success when the service cannot be reached', async () => {
    const offline = new ApiError({ status: 0, problem: { title: 'offline', status: 0 }, isNetworkError: true });
    renderApp('/forgot-password', fakeIdentity({ requestPasswordReset: vi.fn().mockRejectedValue(offline) }));
    await screen.findByRole('heading', { level: 1, name: /reset your password/i });

    await typed.type(screen.getByLabelText('Email address'), 'someone@example.test');
    await typed.click(screen.getByRole('button', { name: 'Send reset link' }));

    expect(await screen.findByRole('alert')).toHaveTextContent(/could not reach elysium/i);
    expect(screen.queryByText(/if an account matches/i)).not.toBeInTheDocument();
  });

  it('reserves the reset page without reading anything from the address', async () => {
    renderApp('/reset-password?token=SECRET-TOKEN-VALUE');

    expect(await screen.findByRole('heading', { level: 1, name: /choose a new password/i })).toBeInTheDocument();
    expect(document.body.textContent).not.toContain('SECRET-TOKEN-VALUE');
  });
});

describe('Sign-in entry points', () => {
  it('leads Home to Login and Signup', async () => {
    renderApp('/dashboard');

    expect(await screen.findByRole('link', { name: 'Sign in' })).toHaveAttribute('href', expect.stringContaining('/login'));
    fireEvent.click(screen.getByRole('link', { name: 'Create account' }));

    expect(await screen.findByRole('heading', { level: 1, name: /create your account/i })).toBeInTheDocument();
  });
});
