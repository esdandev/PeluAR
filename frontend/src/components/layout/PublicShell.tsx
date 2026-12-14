import { useRef, type ReactNode } from 'react';
import { Link } from '@tanstack/react-router';
import { Icon, Logo } from '../ui';

export function PublicShell({ children }: { children: ReactNode }) {
  const menuRef = useRef<HTMLDialogElement>(null);

  return (
    <div className="flex min-h-dvh flex-col">
      <a href="#main-content" className="sr-only focus:not-sr-only focus:absolute focus:left-4 focus:top-4 focus:z-50 focus:rounded-full focus:bg-brand focus:px-4 focus:py-2 focus:text-sm focus:font-semibold focus:text-white">
        Saltar al contenido
      </a>
      <header className="sticky top-0 z-20 border-b border-line/70 bg-canvas/85 backdrop-blur">
        <div className="mx-auto flex h-16 w-full max-w-6xl items-center justify-between gap-3 px-4 sm:px-8">
          <button type="button" aria-label="Abrir menú" aria-haspopup="dialog" onClick={() => menuRef.current?.showModal()} className="flex size-10 items-center justify-center rounded-full text-ink hover:bg-brand-soft/40">
            <Icon name="menu" size={22} />
          </button>
          <Link to="/" aria-label="PeluAR, inicio" className="mr-auto">
            <Logo />
          </Link>
          <nav className="flex items-center gap-1 text-xs font-semibold text-muted" aria-label="Navegación pública">
            <Link to="/mi-turno" className="rounded-full px-2.5 py-2 transition-colors hover:bg-brand-soft/40 hover:text-ink">
              Mi turno
            </Link>
          </nav>
        </div>
      </header>

      <dialog ref={menuRef} aria-label="Navegación pública" onClick={(event) => { if (event.target === event.currentTarget) menuRef.current?.close(); }} className="fixed inset-y-0 left-0 right-auto m-0 h-dvh max-h-none w-[min(20rem,85vw)] border-0 bg-surface p-0 text-ink shadow-xl backdrop:bg-black/55">
        <div className="flex items-center justify-between border-b border-line px-5 py-4">
          <Logo />
          <button type="button" aria-label="Cerrar menú" onClick={() => menuRef.current?.close()} className="flex size-10 items-center justify-center rounded-full hover:bg-brand-soft/40">
            <Icon name="close" />
          </button>
        </div>
        <nav aria-label="Menú principal" className="space-y-1 p-4">
          <Link to="/" onClick={() => menuRef.current?.close()} className="flex items-center gap-3 rounded-xl px-3 py-3 text-sm font-semibold hover:bg-brand-soft/40">
            <Icon name="calendar" className="text-brand" /> Reservar turno
          </Link>
          <Link to="/mi-turno" onClick={() => menuRef.current?.close()} className="flex items-center gap-3 rounded-xl px-3 py-3 text-sm font-semibold hover:bg-brand-soft/40">
            <Icon name="list" className="text-brand" /> Mi turno
          </Link>
        </nav>
      </dialog>

      <main id="main-content" className="flex-1">{children}</main>

      <footer className="border-t border-line/70 px-5 py-6 text-center text-xs text-muted">
        PeluAR · Gestión y reservas para peluquerías
      </footer>
    </div>
  );
}
