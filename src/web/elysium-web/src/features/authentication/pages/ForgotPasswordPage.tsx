import { AuthLayout } from '../components/AuthLayout';
import { ForgotPasswordForm } from '../components/ForgotPasswordForm';

export function ForgotPasswordPage() {
  return (
    <AuthLayout
      headline={['New beginnings', 'are possible.']}
      subline="A little help today can make a big difference tomorrow."
      tags={['Kindness', 'Safety', 'Brighter Tomorrows']}
    >
      <ForgotPasswordForm />
    </AuthLayout>
  );
}
