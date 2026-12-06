import { useEffect, useMemo, useState } from 'react';
import { Link } from '@tanstack/react-router';
import { Alert, Badge, Button, Card, Field, Icon, PageHeader, Select, cn } from '../../components/ui';
import { listBranches } from '../../features/branches';
import { listProfessionals } from '../../features/professionals';
import { listSchedules } from '../../features/schedules';
import { SchedulesSection } from '../../features/schedules/components/SchedulesSection';
import { TimeOffsSection } from '../../features/schedules/components/TimeOffsSection';
import { listTimeOffs } from '../../features/time-offs';
import { salonDateTimeInputToUtc, toSalonDateInput } from '../../lib/dates';
import { useAsyncData } from '../../lib/use-async-data';

type SchedulesTab = 'schedules' | 'timeoffs';

export function SchedulesPage() {
  const [tab, setTab] = useState<SchedulesTab>('schedules');
  const [branchId, setBranchId] = useState('');
  const [professionalId, setProfessionalId] = useState('');

  const branches = useAsyncData(listBranches, [], []);
  const professionals = useAsyncData(listProfessionals, [], []);

  useEffect(() => {
    if (!branchId && branches.data.length > 0) setBranchId(branches.data[0].id);
  }, [branches.data, branchId]);

  const branchProfessionals = useMemo(
    () => professionals.data.filter((professional) => professional.branchId === branchId),
    [professionals.data, branchId],
  );

  useEffect(() => {
    if (professionalId && !branchProfessionals.some((professional) => professional.id === professionalId)) {
      setProfessionalId('');
    }
  }, [branchProfessionals, professionalId]);

  const schedules = useAsyncData(
    () => (branchId ? listSchedules({ branchId, professionalId: professionalId || undefined }) : Promise.resolve([])),
    [branchId, professionalId],
    [],
  );

  const from = useMemo(() => salonDateTimeInputToUtc(`${toSalonDateInput()}T00:00`), []);
  const timeOffs = useAsyncData(
    () => (branchId ? listTimeOffs({ branchId, professionalId: professionalId || undefined, from }) : Promise.resolve([])),
    [branchId, professionalId, from],
    [],
  );

  const branchName = branches.data.find((branch) => branch.id === branchId)?.name;
  const refresh = () => {
    schedules.reload();
    timeOffs.reload();
  };

  return (
    <div className="mx-auto w-full max-w-4xl space-y-6">
      <PageHeader
        eyebrow="Salón"
        title="Horarios"
        description="Configurá la semana laboral, los bloqueos y los feriados."
        actions={
          <Button variant="secondary" size="sm" onClick={refresh}>
            <Icon name="sparkles" size={15} />
            Actualizar
          </Button>
        }
      />

      <Card className="p-4">
        <div className="grid gap-4 sm:grid-cols-2">
          <Field label="Sucursal" htmlFor="schedules-branch">
            <Select
              id="schedules-branch"
              value={branchId}
              onChange={(event) => {
                setBranchId(event.target.value);
                setProfessionalId('');
              }}
            >
              {branches.data.map((branch) => (
                <option key={branch.id} value={branch.id}>
                  {branch.name}
                </option>
              ))}
            </Select>
          </Field>

          <Field label="Profesional" htmlFor="schedules-professional" hint="Filtrá la vista por profesional.">
            <Select id="schedules-professional" value={professionalId} onChange={(event) => setProfessionalId(event.target.value)}>
              <option value="">Todos</option>
              {branchProfessionals.map((professional) => (
                <option key={professional.id} value={professional.id}>
                  {professional.fullName}
                  {!professional.isActive ? ' (inactivo)' : ''}
                </option>
              ))}
            </Select>
          </Field>
        </div>
      </Card>

      {branches.error && (
        <Alert tone="error" title="No pudimos cargar las sucursales">
          {branches.error}
        </Alert>
      )}

      {!branches.loading && branches.data.length === 0 ? (
        <Alert tone="warning" title="Primero creá una sucursal">
          <p className="mb-3">Los horarios se configuran dentro de una sucursal.</p>
          <Link
            to="/catalog"
            className="inline-flex h-9 items-center gap-2 rounded-full border border-line bg-surface px-4 text-sm font-semibold text-ink"
          >
            Ir al catálogo
            <Icon name="arrow-right" size={14} />
          </Link>
        </Alert>
      ) : (
        <>
          <Card className="p-2">
            <div className="grid grid-cols-2 gap-1" role="tablist" aria-label="Horarios y bloqueos">
              <button
                type="button"
                role="tab"
                id="schedules-tab-schedules"
                aria-selected={tab === 'schedules'}
                aria-controls="schedules-panel-schedules"
                onClick={() => setTab('schedules')}
                className={cn(
                  'flex items-center justify-center gap-2 rounded-2xl px-3 py-2.5 text-sm font-semibold transition-colors',
                  tab === 'schedules' ? 'bg-brand text-white shadow-sm shadow-brand/20' : 'text-muted hover:bg-brand-soft/40 hover:text-ink',
                )}
              >
                <Icon name="clock" size={17} />
                Horarios
                <Badge tone={tab === 'schedules' ? 'brand' : 'neutral'} size="sm" className={tab === 'schedules' ? 'bg-white/15 text-white' : ''}>
                  {schedules.data.length}
                </Badge>
              </button>
              <button
                type="button"
                role="tab"
                id="schedules-tab-timeoffs"
                aria-selected={tab === 'timeoffs'}
                aria-controls="schedules-panel-timeoffs"
                onClick={() => setTab('timeoffs')}
                className={cn(
                  'flex items-center justify-center gap-2 rounded-2xl px-3 py-2.5 text-sm font-semibold transition-colors',
                  tab === 'timeoffs' ? 'bg-brand text-white shadow-sm shadow-brand/20' : 'text-muted hover:bg-brand-soft/40 hover:text-ink',
                )}
              >
                <Icon name="calendar" size={17} />
                Bloqueos
                <Badge tone={tab === 'timeoffs' ? 'brand' : 'neutral'} size="sm" className={tab === 'timeoffs' ? 'bg-white/15 text-white' : ''}>
                  {timeOffs.data.length}
                </Badge>
              </button>
            </div>
          </Card>

          <div id={`schedules-panel-${tab}`} role="tabpanel" aria-labelledby={`schedules-tab-${tab}`}>
            {tab === 'schedules' ? (
              <SchedulesSection
                branchId={branchId}
                professionals={branchProfessionals}
                schedules={schedules.data}
                loading={schedules.loading}
                error={schedules.error}
                reload={schedules.reload}
                filterProfessionalId={professionalId}
              />
            ) : (
              <TimeOffsSection
                branchId={branchId}
                professionals={branchProfessionals}
                timeOffs={timeOffs.data}
                loading={timeOffs.loading}
                error={timeOffs.error}
                reload={timeOffs.reload}
                filterProfessionalId={professionalId}
              />
            )}
          </div>
        </>
      )}

      <p className="text-center text-xs text-muted">
        {branchName ? `Configurando ${branchName}.` : 'Elegí una sucursal para empezar.'}
      </p>
    </div>
  );
}
