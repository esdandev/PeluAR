import { useId, useRef, useState, type ReactNode } from 'react';
import { Link } from '@tanstack/react-router';
import { Icon, Logo, buttonClassName } from '../ui';

export function PublicShell({ children }: { children: ReactNode }) {
  const menuRef = useRef<HTMLDialogElement>(null);
  const drawerId = useId();
  const [menuOpen, setMenuOpen] = useState(false);

  const openMenu = () => {
    setMenuOpen(true);
    menuRef.current?.showModal();
  };

  const closeMenu = () => {
    menuRef.current?.close();
    setMenuOpen(false);
  };

  return (
    <div className="flex min-h-dvh flex-col">
      <a href="#main-content" className="sr-only focus:not-sr-only focus:absolute focus:left-4 focus:top-4 focus:z-50 focus:rounded-full focus:bg-brand focus:px-4 focus:py-2 focus:text-sm focus:font-semibold focus:text-white">
        Saltar al contenido
      </a>
      <header className="sticky top-0 z-20 border-b border-line/80 bg-canvas/90 backdrop-blur-md">
        <div className="mx-auto flex h-16 w-full max-w-6xl items-center justify-between gap-2 px-4 sm:px-8">
          <button type="button" aria-label="Abrir menú" aria-haspopup="dialog" aria-expanded={menuOpen} aria-controls={drawerId} onClick={openMenu} className="flex size-10 shrink-0 items-center justify-center rounded-full text-ink transition-colors hover:bg-brand-soft/70">
            <Icon name="menu" size={20} />
          </button>
          <Link to="/" aria-label="Jorge Ávalos, inicio" className="mr-auto min-w-0">
            <Logo />
          </Link>
          <nav className="flex shrink-0 items-center gap-1.5 text-xs font-semibold" aria-label="Navegación pública">
            <Link to="/mi-turno" className="whitespace-nowrap rounded-full px-3 py-2 text-muted transition-colors hover:bg-brand-soft/60 hover:text-ink">
              Mi turno
            </Link>
            <span className="hidden sm:inline-flex">
              <Link to="/reservar" className={buttonClassName('primary', 'sm')}>
                Reservar
              </Link>
            </span>
          </nav>
        </div>
      </header>

      <dialog id={drawerId} ref={menuRef} aria-label="Navegación pública" onClose={() => setMenuOpen(false)} onClick={(event) => { if (event.target === event.currentTarget) closeMenu(); }} className="fixed inset-y-0 left-0 right-auto m-0 h-[100svh] max-h-none w-[min(20rem,85vw)] border-0 bg-surface p-0 text-ink shadow-2xl backdrop:bg-ink/55">
        <div className="flex h-full flex-col">
          <div className="flex items-center justify-between border-b border-line px-5 py-4">
            <Logo />
            <button type="button" aria-label="Cerrar menú" autoFocus onClick={closeMenu} className="flex size-10 items-center justify-center rounded-full hover:bg-brand-soft/60">
              <Icon name="close" />
            </button>
          </div>
          <nav aria-label="Menú principal" className="flex-1 space-y-1 p-4">
            <Link to="/" onClick={closeMenu} className="flex items-center gap-3 rounded-xl px-3 py-3 text-sm font-semibold text-ink transition-colors hover:bg-brand-soft/60">
              <Icon name="home" className="text-accent" /> Inicio
            </Link>
            <Link to="/reservar" onClick={closeMenu} className="flex items-center gap-3 rounded-xl px-3 py-3 text-sm font-semibold text-ink transition-colors hover:bg-brand-soft/60">
              <Icon name="calendar" className="text-accent" /> Reservar turno
            </Link>
            <Link to="/mi-turno" onClick={closeMenu} className="flex items-center gap-3 rounded-xl px-3 py-3 text-sm font-semibold text-ink transition-colors hover:bg-brand-soft/60">
              <Icon name="list" className="text-accent" /> Mi turno
            </Link>
          </nav>
          <div className="border-t border-line bg-canvas/70 px-5 py-4 text-xs leading-relaxed text-muted">
            <p className="font-semibold uppercase tracking-[0.14em] text-ink">25 de Mayo 412</p>
            <p>San Miguel de Tucumán</p>
            <p className="mt-1">Lun a Sáb · 09:00 a 21:00 hs</p>
          </div>
        </div>
      </dialog>

      <main id="main-content" className="flex-1">{children}</main>

      <footer className="border-t border-line bg-surface/60 px-5 py-8 text-center text-xs text-muted">
        <p className="font-display text-base tracking-[0.06em] text-ink">JORGE ÁVALOS · HAIR &amp; BEAUTY</p>
        <p className="mt-1">25 de Mayo 412, San Miguel de Tucumán · Salón Oficial L&apos;Oréal Professionnel</p>
        <p className="mt-3 text-[11px] text-muted/80">Turnos online con PeluAR</p>
      </footer>
    </div>
  );
}
