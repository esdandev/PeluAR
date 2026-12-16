import { Link, Outlet, useNavigate, useRouterState } from '@tanstack/react-router';
import { formatLongDate, toSalonDateInput } from '../../lib/dates';
import { useAuth } from '../../features/auth';
import { BranchSelector } from '../../features/branches';
import { Icon, Logo, cn, type IconName } from '../ui';

type AppPath = '/dashboard' | '/clients' | '/catalog' | '/schedules' | '/settings';

interface NavItem {
  label: string;
  icon: IconName;
  to: AppPath;
}

const navItems: NavItem[] = [
  { label: 'Agenda', icon: 'calendar', to: '/dashboard' },
  { label: 'Clientes', icon: 'users', to: '/clients' },
  { label: 'Catálogo', icon: 'briefcase', to: '/catalog' },
  { label: 'Días no hábiles', icon: 'clock', to: '/schedules' },
  { label: 'Configuración', icon: 'settings', to: '/settings' },
];

export function DashboardShell() {
  const { session, logout } = useAuth();
  const navigate = useNavigate();
  const pathname = useRouterState({ select: (state) => state.location.pathname });

  const handleLogout = () => {
    logout();
    void navigate({ to: '/login' });
  };

  return (
    <div className="min-h-dvh lg:flex">
      <a href="#main-content" className="sr-only focus:not-sr-only focus:absolute focus:left-4 focus:top-4 focus:z-50 focus:rounded-full focus:bg-brand focus:px-4 focus:py-2 focus:text-sm focus:font-semibold focus:text-white">
        Saltar al contenido
      </a>

      <aside className="hidden w-64 shrink-0 border-r border-line/80 bg-surface/70 px-4 py-6 lg:sticky lg:top-0 lg:flex lg:h-dvh lg:flex-col lg:overflow-y-auto">
        <div className="px-2">
          <Link to="/" aria-label="PeluAR, ir al sitio público">
            <Logo />
          </Link>
        </div>

        <div className="mt-6 px-2">
          <BranchSelector />
        </div>

        <div className="mt-8 flex-1">
          <p className="px-3 text-[10px] font-semibold uppercase tracking-[0.2em] text-muted">Salón</p>
          <nav className="mt-3 space-y-1" aria-label="Navegación principal">
            {navItems.map((item) => (
              <SidebarItem key={item.label} item={item} active={isActive(pathname, item)} />
            ))}
          </nav>
        </div>

        <div className="rounded-2xl border border-line bg-canvas/70 p-3">
          <p className="text-[10px] font-semibold uppercase tracking-[0.16em] text-muted">{formatLongDate(toSalonDateInput())}</p>
          <p className="mt-2 truncate text-sm font-medium text-ink">{session?.email}</p>
          <div className="mt-3 flex flex-col items-start gap-2">
            <Link to="/" className="inline-flex items-center gap-2 text-xs font-semibold text-muted transition-colors hover:text-ink">
              <Icon name="arrow-right" size={14} />
              Ver sitio público
            </Link>
            <button
              type="button"
              onClick={handleLogout}
              className="inline-flex items-center gap-2 text-xs font-semibold text-muted transition-colors hover:text-danger"
            >
              <Icon name="logout" size={15} />
              Cerrar sesión
            </button>
          </div>
        </div>
      </aside>

      <div className="flex min-h-dvh flex-1 flex-col">
        <header className="sticky top-0 z-20 flex min-h-16 flex-col items-stretch justify-center gap-2 border-b border-line/70 bg-canvas/95 px-4 py-2 backdrop-blur lg:hidden">
          <Link to="/" aria-label="PeluAR, ir al sitio público">
            <Logo />
          </Link>
          <div className="flex items-center gap-2">
            <span className="max-w-32 truncate text-xs text-muted">{session?.email}</span>
            <button
              type="button"
              onClick={handleLogout}
              className="flex size-9 items-center justify-center rounded-full border border-line bg-surface text-muted transition-colors hover:text-danger"
              aria-label="Cerrar sesión"
            >
              <Icon name="logout" size={16} />
            </button>
          </div>
          <div>
            <BranchSelector />
          </div>
        </header>

        <main id="main-content" className="flex-1 px-4 pb-24 pt-5 sm:px-6 sm:pt-7 lg:px-8 lg:pb-8">
          <Outlet />
        </main>

        <nav
          className="fixed inset-x-0 bottom-0 z-20 grid grid-cols-5 border-t border-line/80 bg-surface/95 px-2 pb-[max(0.5rem,env(safe-area-inset-bottom))] pt-2 backdrop-blur lg:hidden"
          aria-label="Navegación principal"
        >
          {navItems.map((item) => (
            <MobileItem key={item.label} item={item} active={isActive(pathname, item)} />
          ))}
        </nav>
      </div>
    </div>
  );
}

function isActive(pathname: string, item: NavItem): boolean {
  return pathname === item.to || pathname.startsWith(`${item.to}/`);
}

function SidebarItem({ item, active }: { item: NavItem; active: boolean }) {
  return (
    <Link
      to={item.to}
      aria-current={active ? 'page' : undefined}
      className={cn(
        'flex items-center gap-3 rounded-2xl px-3 py-2.5 text-sm font-medium transition-colors',
        active ? 'bg-brand text-white shadow-sm shadow-brand/20' : 'text-muted hover:bg-brand-soft/40 hover:text-ink',
      )}
    >
      <Icon name={item.icon} size={18} />
      <span className="flex-1">{item.label}</span>
    </Link>
  );
}

function MobileItem({ item, active }: { item: NavItem; active: boolean }) {
  return (
    <Link
      to={item.to}
      aria-current={active ? 'page' : undefined}
      className={cn(
        'flex min-h-11 flex-col items-center justify-center gap-1 rounded-xl px-1 py-1.5 transition-colors',
        active ? 'text-brand' : 'text-muted',
      )}
    >
      <Icon name={item.icon} size={19} />
      <span className="text-center text-[10px] font-semibold leading-tight">{item.label}</span>
    </Link>
  );
}
