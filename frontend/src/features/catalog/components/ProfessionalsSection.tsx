import { useState } from 'react';
import { useForm } from 'react-hook-form';
import {
  Alert,
  Badge,
  Button,
  Card,
  CardLabel,
  EmptyState,
  Field,
  Icon,
  Input,
  Select,
  Skeleton,
} from '../../../components/ui';
import type { Branch } from '../../branches';
import {
  createProfessional,
  updateProfessional,
  type Professional,
} from '../../professionals';
import type { Service } from '../../services';

interface ProfessionalsSectionProps {
  branches: Branch[];
  services: Service[];
  professionals: Professional[];
  loading: boolean;
  error: string | null;
  reload: () => void;
}

interface ProfessionalFormValues {
  branchId: string;
  fullName: string;
  isActive: boolean;
}

export function ProfessionalsSection({
  branches,
  services,
  professionals,
  loading,
  error,
  reload,
}: ProfessionalsSectionProps) {
  const [editing, setEditing] = useState<Professional | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [selectedServiceIds, setSelectedServiceIds] = useState<string[]>([]);
  const [servicesError, setServicesError] = useState<string | null>(null);
  const [notice, setNotice] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);

  const {
    register,
    handleSubmit,
    reset,
    watch,
    formState: { errors, isSubmitting },
  } = useForm<ProfessionalFormValues>({
    defaultValues: { branchId: '', fullName: '', isActive: true },
  });

  const branchId = watch('branchId');
  const branchServices = services.filter((service) => service.branchId === branchId);
  const selectedForBranch = selectedServiceIds.filter((id) => branchServices.some((service) => service.id === id));

  const openCreate = () => {
    setEditing(null);
    setShowForm(true);
    setSelectedServiceIds([]);
    setServicesError(null);
    setNotice(null);
    reset({ branchId: branches[0]?.id ?? '', fullName: '', isActive: true });
  };

  const openEdit = (professional: Professional) => {
    setEditing(professional);
    setShowForm(true);
    setSelectedServiceIds(professional.serviceIds);
    setServicesError(null);
    setNotice(null);
    reset({ branchId: professional.branchId, fullName: professional.fullName, isActive: professional.isActive });
  };

  const toggleService = (serviceId: string) => {
    setServicesError(null);
    setSelectedServiceIds((current) =>
      current.includes(serviceId) ? current.filter((id) => id !== serviceId) : [...current, serviceId],
    );
  };

  const onSubmit = handleSubmit(async (values) => {
    setActionError(null);
    setNotice(null);
    const serviceIds = selectedServiceIds.filter((id) => branchServices.some((service) => service.id === id));
    if (serviceIds.length === 0) {
      setServicesError('Elegí al menos un servicio.');
      return;
    }

    try {
      if (editing) {
        await updateProfessional(editing.id, {
          fullName: values.fullName.trim(),
          isActive: values.isActive,
          serviceIds,
        });
      } else {
        await createProfessional({
          branchId: values.branchId,
          fullName: values.fullName.trim(),
          serviceIds,
        });
      }

      setShowForm(false);
      setEditing(null);
      setSelectedServiceIds([]);
      setNotice(editing ? 'Profesional actualizado.' : 'Profesional creado.');
      reload();
    } catch (cause) {
      setActionError(cause instanceof Error ? cause.message : 'No se pudo guardar el profesional.');
    }
  });

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between gap-3">
        <div>
          <h2 className="font-display text-xl text-ink">Profesionales</h2>
          <p className="mt-1 text-sm text-muted">Quién atiende y qué servicios tiene habilitados.</p>
        </div>
        <Button size="sm" onClick={openCreate} disabled={branches.length === 0}>
          <Icon name="plus" size={15} />
          Agregar
        </Button>
      </div>

      {branches.length === 0 && !loading && (
        <Alert tone="warning" title="Primero creá una sucursal">
          Los profesionales se cargan dentro de una sucursal.
        </Alert>
      )}

      {notice && <Alert tone="success" onDismiss={() => setNotice(null)}>{notice}</Alert>}
      {actionError && <Alert tone="error" onDismiss={() => setActionError(null)}>{actionError}</Alert>}

      {showForm && (
        <Card className="space-y-4">
          <div>
            <CardLabel>{editing ? 'Editar profesional' : 'Nuevo profesional'}</CardLabel>
            <p className="mt-1 text-sm text-muted">Solo los servicios habilitados se ofrecen al reservar.</p>
          </div>

          <form className="space-y-4" onSubmit={onSubmit} noValidate>
            <div className="grid gap-4 sm:grid-cols-2">
              <Field label="Sucursal" htmlFor="professional-branch" required error={errors.branchId?.message}>
                <Select
                  id="professional-branch"
                  disabled={Boolean(editing)}
                  invalid={Boolean(errors.branchId)}
                  {...register('branchId', { required: 'Elegí una sucursal.' })}
                >
                  <option value="">Elegí una sucursal</option>
                  {branches.map((branch) => (
                    <option key={branch.id} value={branch.id}>
                      {branch.name}
                    </option>
                  ))}
                </Select>
              </Field>

              <Field label="Nombre" htmlFor="professional-name" required error={errors.fullName?.message}>
                <Input
                  id="professional-name"
                  placeholder="Ej. Ana"
                  invalid={Boolean(errors.fullName)}
                  {...register('fullName', {
                    required: 'Ingresá el nombre del profesional.',
                    maxLength: { value: 150, message: 'El nombre no puede superar los 150 caracteres.' },
                  })}
                />
              </Field>
            </div>

            <div className="space-y-2">
              <p className="text-sm font-medium text-ink">Servicios habilitados</p>
              {!branchId ? (
                <p className="text-sm text-muted">Elegí una sucursal para ver sus servicios.</p>
              ) : branchServices.length === 0 ? (
                <p className="text-sm text-muted">Esta sucursal todavía no tiene servicios cargados.</p>
              ) : (
                <div className="grid gap-2 sm:grid-cols-2">
                  {branchServices.map((service) => (
                    <label
                      key={service.id}
                      className="flex items-center gap-2.5 rounded-2xl border border-line bg-canvas/40 px-3 py-2.5 text-sm text-ink"
                    >
                      <input
                        type="checkbox"
                        className="size-4 accent-brand"
                        checked={selectedForBranch.includes(service.id)}
                        onChange={() => toggleService(service.id)}
                      />
                      <span className="min-w-0 flex-1 truncate">{service.name}</span>
                      {!service.isActive && <Badge tone="neutral" size="sm">Inactivo</Badge>}
                    </label>
                  ))}
                </div>
              )}
              {servicesError && <p className="text-xs font-medium text-danger">{servicesError}</p>}
            </div>

            {editing && (
              <label className="flex items-center gap-2.5 text-sm text-ink">
                <input type="checkbox" className="size-4 accent-brand" {...register('isActive')} />
                Profesional activo
              </label>
            )}

            <div className="flex flex-col gap-2 sm:flex-row sm:justify-end">
              <Button type="button" variant="ghost" onClick={() => setShowForm(false)}>
                Cancelar
              </Button>
              <Button type="submit" loading={isSubmitting}>
                Guardar
              </Button>
            </div>
          </form>
        </Card>
      )}

      {error ? (
        <Alert tone="error" title="No pudimos cargar los profesionales">
          <div className="flex flex-wrap items-center gap-3">
            <span>{error}</span>
            <Button variant="secondary" size="sm" onClick={reload}>
              Reintentar
            </Button>
          </div>
        </Alert>
      ) : loading ? (
        <div className="space-y-2">
          {Array.from({ length: 2 }).map((_, index) => (
            <Skeleton key={index} className="h-24 w-full rounded-3xl" />
          ))}
        </div>
      ) : professionals.length === 0 ? (
        <EmptyState icon="users" title="Sin profesionales" description="Creá el primer profesional y habilitá los servicios que puede atender." />
      ) : (
        <div className="space-y-2">
          {professionals.map((professional) => {
            const branch = branches.find((item) => item.id === professional.branchId);
            const professionalServices = services.filter((service) => professional.serviceIds.includes(service.id));
            return (
              <div key={professional.id} className="space-y-2 rounded-3xl border border-line bg-surface p-4">
                <div className="flex items-center gap-3">
                  <span className="flex size-10 shrink-0 items-center justify-center rounded-2xl bg-brand-soft/60 text-brand-dark">
                    <Icon name="user" size={17} />
                  </span>
                  <div className="min-w-0 flex-1">
                    <div className="flex flex-wrap items-center gap-2">
                      <p className="truncate font-semibold text-ink">{professional.fullName}</p>
                      <Badge tone={professional.isActive ? 'success' : 'neutral'} size="sm">
                        {professional.isActive ? 'Activo' : 'Inactivo'}
                      </Badge>
                    </div>
                    <p className="mt-0.5 truncate text-xs text-muted">{branch?.name ?? 'Sucursal'}</p>
                  </div>
                  <Button variant="secondary" size="sm" onClick={() => openEdit(professional)}>
                    Editar
                  </Button>
                </div>
                <div className="flex flex-wrap gap-1.5 pl-13">
                  {professionalServices.length === 0 ? (
                    <span className="text-xs text-muted">Sin servicios habilitados</span>
                  ) : (
                    professionalServices.map((service) => (
                      <Badge key={service.id} tone="neutral" size="sm">
                        {service.name}
                      </Badge>
                    ))
                  )}
                </div>
              </div>
            );
          })}
        </div>
      )}
    </div>
  );
}
