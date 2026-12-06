import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { Link } from '@tanstack/react-router';
import {
  Alert,
  Badge,
  Button,
  Card,
  EmptyState,
  Field,
  Icon,
  Input,
  PageHeader,
  SkeletonList,
} from '../../components/ui';
import { searchClients, type ClientSummary } from '../../features/clients';
import { useAsyncData } from '../../lib/use-async-data';

interface SearchFormValues {
  search: string;
}

export function ClientsPage() {
  const [query, setQuery] = useState('');
  const clients = useAsyncData(() => searchClients(query), [query], []);
  const { register, handleSubmit, reset } = useForm<SearchFormValues>({
    defaultValues: { search: '' },
  });

  const onSubmit = handleSubmit((values) => setQuery(values.search.trim()));

  const clearSearch = () => {
    reset({ search: '' });
    setQuery('');
  };

  return (
    <div className="mx-auto w-full max-w-4xl space-y-6">
      <PageHeader
        eyebrow="Salón"
        title="Clientes"
        description="Buscá por nombre o teléfono, editá la ficha y revisá el historial de turnos."
        actions={<Badge tone="brand">{clients.loading ? '…' : `${clients.data.length} clientes`}</Badge>}
      />

      <Card className="p-4 sm:p-5">
        <form className="flex flex-col gap-3 sm:flex-row sm:items-end" onSubmit={onSubmit} role="search" noValidate>
          <div className="flex-1">
            <Field label="Buscar cliente" htmlFor="clients-search">
              <Input
                id="clients-search"
                placeholder="Nombre o teléfono"
                autoComplete="off"
                {...register('search')}
              />
            </Field>
          </div>
          <div className="flex gap-2">
            {query && (
              <Button type="button" variant="ghost" onClick={clearSearch}>
                Limpiar
              </Button>
            )}
            <Button type="submit">
              <Icon name="search" size={16} />
              Buscar
            </Button>
          </div>
        </form>
      </Card>

      {clients.error ? (
        <Alert tone="error" title="No pudimos cargar los clientes">
          <div className="flex flex-wrap items-center gap-3">
            <span>{clients.error}</span>
            <Button variant="secondary" size="sm" onClick={clients.reload}>
              Reintentar
            </Button>
          </div>
        </Alert>
      ) : clients.loading ? (
        <SkeletonList rows={5} />
      ) : clients.data.length === 0 ? (
        <EmptyState
          icon="users"
          title={query ? 'No encontramos clientes' : 'Todavía no hay clientes'}
          description={
            query
              ? 'Probá con otro nombre o teléfono.'
              : 'Los clientes aparecen acá cuando reservan un turno o se cargan desde la agenda.'
          }
          action={
            query ? (
              <Button variant="secondary" size="sm" onClick={clearSearch}>
                Ver todos
              </Button>
            ) : undefined
          }
        />
      ) : (
        <div className="space-y-2" aria-label="Listado de clientes">
          {clients.data.map((client) => (
            <ClientRow key={client.id} client={client} />
          ))}
        </div>
      )}
    </div>
  );
}

function ClientRow({ client }: { client: ClientSummary }) {
  const initial = client.fullName.trim().charAt(0).toUpperCase() || '?';

  return (
    <Link
      to="/clients/$clientId"
      params={{ clientId: client.id }}
      className="flex items-center gap-3 rounded-3xl border border-line bg-surface p-4 shadow-[0_14px_40px_-34px_rgb(35_28_24_/_0.5)] transition-colors hover:border-brand/40 hover:bg-brand-soft/20"
    >
      <span className="flex size-11 shrink-0 items-center justify-center rounded-2xl bg-brand-soft/60 font-display text-lg text-brand-dark">
        {initial}
      </span>
      <span className="min-w-0 flex-1">
        <span className="block truncate font-semibold text-ink">{client.fullName}</span>
        <span className="mt-0.5 flex items-center gap-1.5 text-sm text-muted">
          <Icon name="phone" size={13} />
          {client.phone}
        </span>
      </span>
      <Icon name="chevron-right" size={18} className="shrink-0 text-muted" />
    </Link>
  );
}
