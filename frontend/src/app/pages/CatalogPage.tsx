import { useState } from 'react';
import { Badge, Button, Card, Icon, PageHeader, cn, type IconName } from '../../components/ui';
import { listBranches, useBranchSelection } from '../../features/branches';
import { listProfessionals } from '../../features/professionals';
import { listServices } from '../../features/services';
import { BranchesSection } from '../../features/catalog/components/BranchesSection';
import { ProfessionalsSection } from '../../features/catalog/components/ProfessionalsSection';
import { ServicesSection } from '../../features/catalog/components/ServicesSection';
import { useAsyncData } from '../../lib/use-async-data';

type CatalogTab = 'services' | 'professionals' | 'branches';

const tabs: Array<{ id: CatalogTab; label: string; icon: IconName }> = [
  { id: 'services', label: 'Servicios', icon: 'scissors' },
  { id: 'professionals', label: 'Profesionales', icon: 'users' },
  { id: 'branches', label: 'Sucursales', icon: 'briefcase' },
];

export function CatalogPage() {
  const [tab, setTab] = useState<CatalogTab>(() => window.location.hash === '#profesionales' ? 'professionals' : 'services');
  const { branchId, branches: selectedBranches } = useBranchSelection();
  const branches = useAsyncData(listBranches, [], []);
  const services = useAsyncData(listServices, [], []);
  const professionals = useAsyncData(listProfessionals, [], []);
  const activeBranches = selectedBranches.filter((branch) => branch.id === branchId);
  const activeServices = services.data.filter((service) => service.branchId === branchId);
  const activeProfessionals = professionals.data.filter((professional) => professional.branchId === branchId);

  const counts: Record<CatalogTab, number> = {
    services: activeServices.length,
    professionals: activeProfessionals.length,
    branches: branches.data.length,
  };

  const refreshAll = () => {
    branches.reload();
    services.reload();
    professionals.reload();
  };

  return (
    <div className="mx-auto w-full max-w-4xl space-y-6">
      <PageHeader
        eyebrow="Salón"
        title="Catálogo"
        description="Administrá las sucursales, los servicios y los profesionales que atienden."
        actions={
          <Button variant="secondary" size="sm" onClick={refreshAll}>
            <Icon name="sparkles" size={15} />
            Actualizar
          </Button>
        }
      />

      <Card className="p-2">
        <div className="grid grid-cols-3 gap-1" role="tablist" aria-label="Secciones del catálogo">
          {tabs.map((item) => (
            <button
              key={item.id}
              type="button"
              role="tab"
              id={`catalog-tab-${item.id}`}
              aria-selected={tab === item.id}
              aria-controls={`catalog-panel-${item.id}`}
              onClick={() => setTab(item.id)}
              className={cn(
                'flex flex-col items-center justify-center gap-1 rounded-2xl px-2 py-2.5 text-xs font-semibold transition-colors sm:flex-row sm:gap-2 sm:text-sm',
                tab === item.id ? 'bg-brand text-white shadow-sm shadow-brand/20' : 'text-muted hover:bg-brand-soft/40 hover:text-ink',
              )}
            >
              <Icon name={item.icon} size={17} />
              <span>{item.label}</span>
              <Badge tone={tab === item.id ? 'brand' : 'neutral'} size="sm" className={tab === item.id ? 'bg-white/15 text-white' : ''}>
                {counts[item.id]}
              </Badge>
            </button>
          ))}
        </div>
      </Card>

      <div
        id={`catalog-panel-${tab}`}
        role="tabpanel"
        aria-labelledby={`catalog-tab-${tab}`}
        className="space-y-4"
      >
        {tab === 'services' && (
          <ServicesSection
            branches={activeBranches}
            services={activeServices}
            loading={services.loading}
            error={services.error}
            reload={services.reload}
          />
        )}
        {tab === 'professionals' && (
          <ProfessionalsSection
            branches={activeBranches}
            services={activeServices}
            professionals={activeProfessionals}
            loading={professionals.loading}
            error={professionals.error}
            reload={professionals.reload}
          />
        )}
        {tab === 'branches' && (
          <BranchesSection
            branches={branches.data}
            loading={branches.loading}
            error={branches.error}
            reload={branches.reload}
          />
        )}
      </div>
    </div>
  );
}
