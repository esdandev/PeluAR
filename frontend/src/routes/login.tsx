import { createFileRoute } from '@tanstack/react-router';

export const Route = createFileRoute('/login')({
  component: LoginPage,
});

function LoginPage() {
  return (
    <main className="flex min-h-dvh items-center justify-center px-6">
      <p className="text-sm text-muted">Ingreso del salón</p>
    </main>
  );
}
