import { createFileRoute } from '@tanstack/react-router';
import { ClientDetailPage } from '../../../app/pages/ClientDetailPage';

export const Route = createFileRoute('/_app/clients/$clientId')({
  component: ClientDetailRoute,
});

function ClientDetailRoute() {
  const { clientId } = Route.useParams();
  return <ClientDetailPage clientId={clientId} />;
}
