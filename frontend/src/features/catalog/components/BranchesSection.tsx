import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { Alert, Button, Card, CardLabel, EmptyState, Field, Icon, Input, Skeleton } from '../../../components/ui';
import { createBranch, updateBranch, type Branch } from '../../branches';

interface BranchesSectionProps {
  branches: Branch[];
  loading: boolean;
  error: string | null;
  reload: () => void;
}

interface BranchFormValues {
  name: string;
}

export function BranchesSection({ branches, loading, error, reload }: BranchesSectionProps) {
  const [editing, setEditing] = useState<Branch | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [notice, setNotice] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<BranchFormValues>({ defaultValues: { name: '' } });

  const openCreate = () => {
    setEditing(null);
    setShowForm(true);
    setNotice(null);
    reset({ name: '' });
  };

  const openEdit = (branch: Branch) => {
    setEditing(branch);
    setShowForm(true);
    setNotice(null);
    reset({ name: branch.name });
  };

  const onSubmit = handleSubmit(async (values) => {
    setActionError(null);
    setNotice(null);
    try {
      if (editing) await updateBranch(editing.id, { name: values.name.trim() });
      else await createBranch({ name: values.name.trim() });

      setShowForm(false);
      setEditing(null);
      reset({ name: '' });
      setNotice(editing ? 'Sucursal actualizada.' : 'Sucursal creada.');
      reload();
    } catch (cause) {
      setActionError(cause instanceof Error ? cause.message : 'No se pudo guardar la sucursal.');
    }
  });

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between gap-3">
        <div>
          <h2 className="font-display text-xl text-ink">Sucursales</h2>
          <p className="mt-1 text-sm text-muted">El local o los locales donde se atiende.</p>
        </div>
        <Button size="sm" onClick={openCreate}>
          <Icon name="plus" size={15} />
          Agregar
        </Button>
      </div>

      {notice && <Alert tone="success" onDismiss={() => setNotice(null)}>{notice}</Alert>}
      {actionError && <Alert tone="error" onDismiss={() => setActionError(null)}>{actionError}</Alert>}

      {showForm && (
        <Card className="space-y-4">
          <div>
            <CardLabel>{editing ? 'Editar sucursal' : 'Nueva sucursal'}</CardLabel>
            <p className="mt-1 text-sm text-muted">El nombre se usa en la agenda y en la reserva pública.</p>
          </div>
          <form className="space-y-4" onSubmit={onSubmit} noValidate>
            <Field label="Nombre" htmlFor="branch-name" required error={errors.name?.message}>
              <Input
                id="branch-name"
                placeholder="Ej. Casa Central"
                invalid={Boolean(errors.name)}
                {...register('name', {
                  required: 'Ingresá el nombre de la sucursal.',
                  maxLength: { value: 120, message: 'El nombre no puede superar los 120 caracteres.' },
                })}
              />
            </Field>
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
        <Alert tone="error" title="No pudimos cargar las sucursales">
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
            <Skeleton key={index} className="h-20 w-full rounded-3xl" />
          ))}
        </div>
      ) : branches.length === 0 ? (
        <EmptyState icon="briefcase" title="Sin sucursales" description="Creá la primera sucursal para empezar a cargar servicios y horarios." />
      ) : (
        <div className="space-y-2">
          {branches.map((branch) => (
            <div key={branch.id} className="flex items-center gap-3 rounded-3xl border border-line bg-surface p-4">
              <span className="flex size-10 shrink-0 items-center justify-center rounded-2xl bg-brand-soft/60 text-brand-dark">
                <Icon name="briefcase" size={17} />
              </span>
              <div className="min-w-0 flex-1">
                <p className="truncate font-semibold text-ink">{branch.name}</p>
                <p className="text-xs text-muted">Sucursal activa</p>
              </div>
              <Button variant="secondary" size="sm" onClick={() => openEdit(branch)}>
                Editar
              </Button>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
