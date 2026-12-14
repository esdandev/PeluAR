import { useState, type ChangeEvent } from 'react';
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
import { createService, updateService, uploadServicePhoto, type Service } from '../../services';
import { formatCurrency } from '../../../lib/dates';

interface ServicesSectionProps {
  branches: Branch[];
  services: Service[];
  loading: boolean;
  error: string | null;
  reload: () => void;
}

interface ServiceFormValues {
  branchId: string;
  name: string;
  durationMinutes: number;
  bufferMinutes: number;
  price: number;
  isActive: boolean;
}

export function ServicesSection({ branches, services, loading, error, reload }: ServicesSectionProps) {
  const [editing, setEditing] = useState<Service | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [notice, setNotice] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [photoFile, setPhotoFile] = useState<File | null>(null);
  const [photoPreview, setPhotoPreview] = useState<string | null>(null);

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<ServiceFormValues>({
    defaultValues: {
      branchId: '',
      name: '',
      durationMinutes: 30,
      bufferMinutes: 5,
      price: 0,
      isActive: true,
    },
  });

  const openCreate = () => {
    setEditing(null);
    setShowForm(true);
    setNotice(null);
    setPhotoFile(null);
    setPhotoPreview(null);
    reset({
      branchId: branches[0]?.id ?? '',
      name: '',
      durationMinutes: 30,
      bufferMinutes: 5,
      price: 0,
      isActive: true,
    });
  };

  const openEdit = (service: Service) => {
    setEditing(service);
    setShowForm(true);
    setNotice(null);
    setPhotoFile(null);
    setPhotoPreview(service.photoUrl);
    reset({
      branchId: service.branchId,
      name: service.name,
      durationMinutes: service.durationMinutes,
      bufferMinutes: service.bufferMinutes,
      price: service.price,
      isActive: service.isActive,
    });
  };

  const handlePhotoChange = (event: ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0] ?? null;
    setPhotoFile(file);
    if (file) {
      setPhotoPreview(URL.createObjectURL(file));
    }
  };

  const onSubmit = handleSubmit(async (values) => {
    setActionError(null);
    setNotice(null);
    try {
      const saved = editing
        ? await updateService(editing.id, {
            name: values.name.trim(),
            durationMinutes: values.durationMinutes,
            bufferMinutes: values.bufferMinutes,
            price: values.price,
            isActive: values.isActive,
          })
        : await createService({
            branchId: values.branchId,
            name: values.name.trim(),
            durationMinutes: values.durationMinutes,
            bufferMinutes: values.bufferMinutes,
            price: values.price,
          });

      if (photoFile) {
        await uploadServicePhoto(saved.id, photoFile);
      }

      setShowForm(false);
      setEditing(null);
      setPhotoFile(null);
      setPhotoPreview(null);
      setNotice(editing ? 'Servicio actualizado.' : 'Servicio creado.');
      reload();
    } catch (cause) {
      setActionError(cause instanceof Error ? cause.message : 'No se pudo guardar el servicio.');
    }
  });

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between gap-3">
        <div>
          <h2 className="font-display text-xl text-ink">Servicios</h2>
          <p className="mt-1 text-sm text-muted">Duración, limpieza y precio de cada servicio.</p>
        </div>
        <Button size="sm" onClick={openCreate} disabled={branches.length === 0}>
          <Icon name="plus" size={15} />
          Agregar
        </Button>
      </div>

      {branches.length === 0 && !loading && (
        <Alert tone="warning" title="Primero creá una sucursal">
          Los servicios se cargan dentro de una sucursal.
        </Alert>
      )}

      {notice && <Alert tone="success" onDismiss={() => setNotice(null)}>{notice}</Alert>}
      {actionError && <Alert tone="error" onDismiss={() => setActionError(null)}>{actionError}</Alert>}

      {showForm && (
        <Card className="space-y-4">
          <div>
            <CardLabel>{editing ? 'Editar servicio' : 'Nuevo servicio'}</CardLabel>
            <p className="mt-1 text-sm text-muted">El buffer es el tiempo de limpieza entre turnos.</p>
          </div>

          <form className="space-y-4" onSubmit={onSubmit} noValidate>
            <div className="grid gap-4 sm:grid-cols-2">
              <Field label="Sucursal" htmlFor="service-branch" required error={errors.branchId?.message}>
                <Select
                  id="service-branch"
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

              <Field label="Nombre" htmlFor="service-name" required error={errors.name?.message}>
                <Input
                  id="service-name"
                  placeholder="Ej. Corte"
                  invalid={Boolean(errors.name)}
                  {...register('name', {
                    required: 'Ingresá el nombre del servicio.',
                    maxLength: { value: 120, message: 'El nombre no puede superar los 120 caracteres.' },
                  })}
                />
              </Field>

              <Field label="Duración (min)" htmlFor="service-duration" required error={errors.durationMinutes?.message}>
                <Input
                  id="service-duration"
                  type="number"
                  min={1}
                  step={5}
                  invalid={Boolean(errors.durationMinutes)}
                  {...register('durationMinutes', {
                    valueAsNumber: true,
                    validate: (value) => (Number.isFinite(value) && value > 0) || 'La duración debe ser mayor a cero.',
                  })}
                />
              </Field>

              <Field label="Buffer de limpieza" htmlFor="service-buffer" error={errors.bufferMinutes?.message}>
                <Select id="service-buffer" {...register('bufferMinutes', { valueAsNumber: true })}>
                  <option value={0}>Sin buffer</option>
                  <option value={5}>5 minutos</option>
                  <option value={10}>10 minutos</option>
                </Select>
              </Field>

              <Field label="Precio" htmlFor="service-price" required error={errors.price?.message}>
                <Input
                  id="service-price"
                  type="number"
                  min={0}
                  step="0.01"
                  invalid={Boolean(errors.price)}
                  {...register('price', {
                    valueAsNumber: true,
                    validate: (value) => (Number.isFinite(value) && value >= 0) || 'El precio no puede ser negativo.',
                  })}
                />
              </Field>

              <Field label="Foto (opcional)" htmlFor="service-photo">
                <div className="space-y-2">
                  <input
                    id="service-photo"
                    type="file"
                    accept="image/jpeg,image/png,image/webp"
                    onChange={handlePhotoChange}
                    className="block w-full text-xs text-muted file:mr-3 file:rounded-full file:border file:border-line file:bg-canvas file:px-3 file:py-1.5 file:text-xs file:font-semibold file:text-ink hover:file:bg-surface"
                  />
                  {photoPreview && (
                    <img src={photoPreview} alt="Vista previa del servicio" className="h-24 w-40 rounded-xl border border-line object-cover" />
                  )}
                </div>
              </Field>
            </div>

            {editing && (
              <label className="flex items-center gap-2.5 text-sm text-ink">
                <input type="checkbox" className="size-4 accent-brand" {...register('isActive')} />
                Servicio activo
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
        <Alert tone="error" title="No pudimos cargar los servicios">
          <div className="flex flex-wrap items-center gap-3">
            <span>{error}</span>
            <Button variant="secondary" size="sm" onClick={reload}>
              Reintentar
            </Button>
          </div>
        </Alert>
      ) : loading ? (
        <div className="space-y-2">
          {Array.from({ length: 3 }).map((_, index) => (
            <Skeleton key={index} className="h-24 w-full rounded-3xl" />
          ))}
        </div>
      ) : services.length === 0 ? (
        <EmptyState icon="scissors" title="Sin servicios" description="Creá el primer servicio para que los clientes puedan reservar." />
      ) : (
        <div className="space-y-2">
          {services.map((service) => {
            const branch = branches.find((item) => item.id === service.branchId);
            return (
              <div key={service.id} className="flex items-center gap-3 rounded-3xl border border-line bg-surface p-4">
                <img
                  src={service.photoUrl ?? '/images/service-placeholder.svg'}
                  alt={service.name}
                  className="size-12 shrink-0 rounded-2xl object-cover"
                />
                <div className="min-w-0 flex-1">
                  <div className="flex flex-wrap items-center gap-2">
                    <p className="truncate font-semibold text-ink">{service.name}</p>
                    <Badge tone={service.isActive ? 'success' : 'neutral'} size="sm">
                      {service.isActive ? 'Activo' : 'Inactivo'}
                    </Badge>
                  </div>
                  <p className="mt-0.5 text-xs leading-relaxed text-muted">
                    {branch?.name ?? 'Sucursal'} · {service.durationMinutes} min · {formatCurrency(service.price)}
                    {service.bufferMinutes > 0 ? ` · ${service.bufferMinutes} min limpieza` : ''}
                  </p>
                </div>
                <Button variant="secondary" size="sm" onClick={() => openEdit(service)}>
                  Editar
                </Button>
              </div>
            );
          })}
        </div>
      )}
    </div>
  );
}
