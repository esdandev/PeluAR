import { useEffect, useMemo, useState } from 'react';
import { Link } from '@tanstack/react-router';
import { Alert, Button, Card, Field, Icon, PageHeader, Select } from '../../components/ui';
import { listBranches } from '../../features/branches';
import { listProfessionals } from '../../features/professionals';
import { HolidaysSection } from '../../features/holidays';
import { TimeOffsSection } from '../../features/schedules/components/TimeOffsSection';
import { listTimeOffs } from '../../features/time-offs';
import { salonDateTimeInputToUtc, toSalonDateInput } from '../../lib/dates';
import { useAsyncData } from '../../lib/use-async-data';

export function SchedulesPage() {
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

  const from = useMemo(() => salonDateTimeInputToUtc(`${toSalonDateInput()}T00:00`), []);
  const timeOffs = useAsyncData(
    () => (branchId ? listTimeOffs({ branchId, professionalId: professionalId || undefined, from }) : Promise.resolve([])),
    [branchId, professionalId, from],
    [],
  );

  const branchName = branches.data.find((branch) => branch.id === branchId)?.name;
  const refresh = () => {
    timeOffs.reload();
  };

  return (
    <div className="mx-auto w-full max-w-4xl space-y-6">
      <PageHeader
        eyebrow="Salón"
        title="Días no hábiles"
        description="Administrá los bloqueos, las vacaciones y los feriados."
        actions={
          <Button variant="secondary" size="sm" onClick={refresh}>
            <Icon name="sparkles" size={15} />
            Actualizar
          </Button>
        }
      />

      <HolidaysSection />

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

      {professionals.error && (
        <Alert tone="error" title="No pudimos cargar los profesionales">
          {professionals.error}
        </Alert>
      )}

      {!branches.loading && !branches.error && branches.data.length === 0 ? (
        <Alert tone="warning" title="Primero creá una sucursal">
          <p className="mb-3">Los bloqueos se configuran dentro de una sucursal.</p>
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
          <TimeOffsSection
            branchId={branchId}
            professionals={branchProfessionals}
            timeOffs={timeOffs.data}
            loading={timeOffs.loading}
            error={timeOffs.error}
            reload={timeOffs.reload}
            filterProfessionalId={professionalId}
          />
        </>
      )}

      <p className="text-center text-xs text-muted">
        {branchName ? `Configurando ${branchName}.` : 'Elegí una sucursal para empezar.'}
      </p>
    </div>
  );
}
