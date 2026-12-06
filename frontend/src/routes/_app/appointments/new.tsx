import { createFileRoute } from '@tanstack/react-router';
import { NewAppointmentPage } from '../../../app/pages/NewAppointmentPage';

export const Route = createFileRoute('/_app/appointments/new')({
  component: NewAppointmentPage,
});
