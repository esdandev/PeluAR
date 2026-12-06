import { createFileRoute, Outlet, redirect, useNavigate } from '@tanstack/react-router';
import { useEffect } from 'react';
import { getStoredSession, useAuth } from '../features/auth';

export const Route = createFileRoute('/_app')({
  beforeLoad: () => {
    if (!getStoredSession()) throw redirect({ to: '/login' });
  },
  component: ProtectedLayout,
});

function ProtectedLayout() {
  const { session } = useAuth();
  const navigate = useNavigate();

  useEffect(() => {
    if (!session) void navigate({ to: '/login' });
  }, [session, navigate]);

  if (!session) return null;
  return <Outlet />;
}
