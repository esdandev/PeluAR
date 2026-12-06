import { Link, Outlet, useNavigate, useRouterState } from '@tanstack/react-router';
import { formatLongDate, toSalonDateInput } from '../../lib/dates';
import { useAuth } from '../../features/auth';
import { Badge, Icon, Logo, cn, type IconName } from '../ui';

interface NavItem {
  label: string;
  icon: IconName;
  to?: '/dashboard' | '/clients' | '/catalog' | '/schedules';
}

const navItems: NavItem[] = [
  { label: 'Agenda', icon: 'calendar', to: '/dashboard' },
  { label: 'Turnos', icon: 'list' },
  { label: 'Clientes', icon: 'users', to: '/clients' },
  { label: 'Catálogo', icon: 'briefcase', to: '/catalog' },
  { label: 'Horarios', icon: 'clock', to: '/schedules' },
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
      <aside className="hidden w-64 shrink-0 border-r border-line/80 bg-surface/70 px-4 py-6 lg:flex lg:flex-col">
        <div className="px-2">
          <Logo />
        </div>

        <div className="mt-10 flex-1">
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
          <button
            type="button"
            onClick={handleLogout}
            className="mt-3 inline-flex items-center gap-2 text-xs font-semibold text-muted transition-colors hover:text-danger"
          >
            <Icon name="logout" size={15} />
            Cerrar sesión
          </button>
        </div>
      </aside>

      <div className="flex min-h-dvh flex-1 flex-col">
        <header className="sticky top-0 z-20 flex h-16 items-center justify-between border-b border-line/70 bg-canvas/85 px-4 backdrop-blur lg:hidden">
          <Logo />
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
        </header>

        <main className="flex-1 px-4 pb-24 pt-5 sm:px-6 sm:pt-7 lg:px-8 lg:pb-8">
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
  if (!item.to) return false;
  return pathname === item.to || pathname.startsWith(`${item.to}/`);
}

function SidebarItem({ item, active }: { item: NavItem; active: boolean }) {
  const content = (
    <>
      <Icon name={item.icon} size={18} />
      <span className="flex-1">{item.label}</span>
      {!item.to && <Badge size="sm" tone="neutral">Pronto</Badge>}
    </>
  );

  const className = cn(
    'flex items-center gap-3 rounded-2xl px-3 py-2.5 text-sm font-medium transition-colors',
    active ? 'bg-brand text-white shadow-sm shadow-brand/20' : 'text-muted hover:bg-brand-soft/40 hover:text-ink',
    !item.to && 'cursor-default opacity-55 hover:bg-transparent hover:text-muted',
  );

  if (!item.to) {
    return (
      <span className={className} aria-disabled="true">
        {content}
      </span>
    );
  }

  return (
    <Link to={item.to} className={className}>
      {content}
    </Link>
  );
}

function MobileItem({ item, active }: { item: NavItem; active: boolean }) {
  const content = (
    <>
      <Icon name={item.icon} size={19} />
      <span className="text-[10px] font-semibold">{item.label}</span>
    </>
  );

  const className = cn(
    'flex flex-col items-center gap-1 rounded-xl py-1.5 transition-colors',
    active ? 'text-brand' : 'text-muted',
    !item.to && 'opacity-45',
  );

  if (!item.to) {
    return (
      <span className={className} aria-disabled="true">
        {content}
      </span>
    );
  }

  return (
    <Link to={item.to} className={className}>
      {content}
    </Link>
  );
}
