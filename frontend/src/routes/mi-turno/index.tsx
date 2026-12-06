import { createFileRoute } from '@tanstack/react-router';
import { LookupPage } from '../../app/pages/LookupPage';

export const Route = createFileRoute('/mi-turno/')({
  component: LookupPage,
});
