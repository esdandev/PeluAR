import type { ReactNode } from 'react';
import { Link } from '@tanstack/react-router';
import { Logo } from '../ui';

export function PublicShell({ children }: { children: ReactNode }) {
  return (
    <div className="flex min-h-dvh flex-col">
      <a href="#main-content" className="sr-only focus:not-sr-only focus:absolute focus:left-4 focus:top-4 focus:z-50 focus:rounded-full focus:bg-brand focus:px-4 focus:py-2 focus:text-sm focus:font-semibold focus:text-white">
        Saltar al contenido
      </a>
      <header className="sticky top-0 z-20 border-b border-line/70 bg-canvas/85 backdrop-blur">
        <div className="mx-auto flex h-16 w-full max-w-6xl items-center justify-between gap-3 px-4 sm:px-8">
          <Link to="/" aria-label="PeluAR, inicio">
            <Logo />
          </Link>
          <nav className="flex items-center gap-1 text-xs font-semibold text-muted" aria-label="Navegación pública">
            <Link to="/reservar" className="rounded-full px-2.5 py-2 transition-colors hover:bg-brand-soft/40 hover:text-ink">
              Reservar
            </Link>
            <Link to="/mi-turno" className="rounded-full px-2.5 py-2 transition-colors hover:bg-brand-soft/40 hover:text-ink">
              Mi turno
            </Link>
            <Link
              to="/login"
              className="rounded-full border border-line bg-surface px-2.5 py-2 text-ink transition-colors hover:border-brand/40"
            >
              Acceso
            </Link>
          </nav>
        </div>
      </header>

      <main id="main-content" className="flex-1">{children}</main>

      <footer className="border-t border-line/70 px-5 py-6 text-center text-xs text-muted">
        PeluAR · Gestión y reservas para peluquerías
      </footer>
    </div>
  );
}
