import { createFileRoute } from '@tanstack/react-router';

export const Route = createFileRoute('/_app/dashboard')({
  component: DashboardPlaceholder,
});

function DashboardPlaceholder() {
  return (
    <main className="flex min-h-dvh items-center justify-center px-6">
      <p className="text-sm text-muted">Dashboard</p>
    </main>
  );
}
