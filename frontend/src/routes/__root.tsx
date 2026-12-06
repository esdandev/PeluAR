import { createRootRoute, Link, Outlet, type ErrorComponentProps } from '@tanstack/react-router';
import { AuthProvider } from '../features/auth';
import { Button, Logo, buttonClassName } from '../components/ui';

export const Route = createRootRoute({
  component: RootLayout,
  notFoundComponent: NotFoundPage,
  errorComponent: RootErrorPage,
});

function RootLayout() {
  return (
    <AuthProvider>
      <Outlet />
    </AuthProvider>
  );
}

function NotFoundPage() {
  return (
    <main className="flex min-h-dvh flex-col items-center justify-center gap-4 px-6 text-center">
      <Logo />
      <p className="text-[11px] font-semibold uppercase tracking-[0.2em] text-brand">Error 404</p>
      <h1 className="font-display text-4xl text-ink">Página no encontrada</h1>
      <p className="max-w-sm text-sm leading-relaxed text-muted">El enlace no existe o cambió de lugar.</p>
      <div className="flex flex-wrap justify-center gap-2">
        <Link to="/" className={buttonClassName('primary', 'sm')}>
          Volver al inicio
        </Link>
        <Link to="/reservar" className={buttonClassName('secondary', 'sm')}>
          Reservar turno
        </Link>
      </div>
    </main>
  );
}

function RootErrorPage({ reset }: ErrorComponentProps) {
  return (
    <main className="flex min-h-dvh flex-col items-center justify-center gap-4 px-6 text-center">
      <Logo />
      <p className="text-[11px] font-semibold uppercase tracking-[0.2em] text-brand">Algo salió mal</p>
      <h1 className="font-display text-4xl text-ink">No pudimos cargar esta pantalla</h1>
      <p className="max-w-sm text-sm leading-relaxed text-muted">
        Probá de nuevo. Si el problema sigue, recargá la página.
      </p>
      <div className="flex flex-wrap justify-center gap-2">
        <Button size="sm" onClick={reset}>
          Reintentar
        </Button>
        <Link to="/" className={buttonClassName('secondary', 'sm')}>
          Volver al inicio
        </Link>
      </div>
    </main>
  );
}
