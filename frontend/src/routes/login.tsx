import { createFileRoute, redirect } from '@tanstack/react-router';
import { LoginPage } from '../app/pages/LoginPage';
import { getStoredSession } from '../features/auth';

export const Route = createFileRoute('/login')({
  beforeLoad: () => {
    if (getStoredSession()) throw redirect({ to: '/dashboard' });
  },
  component: LoginPage,
});
