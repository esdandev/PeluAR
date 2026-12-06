import { createFileRoute } from '@tanstack/react-router';
import { DashboardPage } from '../../app/pages/DashboardPage';

export const Route = createFileRoute('/_app/dashboard')({
  component: DashboardPage,
});
