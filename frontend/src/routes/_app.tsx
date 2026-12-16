import { createFileRoute, redirect, useNavigate } from '@tanstack/react-router';
import { useEffect } from 'react';
import { DashboardShell } from '../components/layout';
import { getStoredSession, useAuth } from '../features/auth';
import { BranchSelectionProvider } from '../features/branches';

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
  return <BranchSelectionProvider><DashboardShell /></BranchSelectionProvider>;
}
