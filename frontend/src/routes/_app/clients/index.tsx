import { createFileRoute } from '@tanstack/react-router';
import { ClientsPage } from '../../../app/pages/ClientsPage';

export const Route = createFileRoute('/_app/clients/')({
  component: ClientsPage,
});
