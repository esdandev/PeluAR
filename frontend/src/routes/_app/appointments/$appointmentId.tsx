import { createFileRoute } from '@tanstack/react-router';
import { AppointmentDetailPage } from '../../../app/pages/AppointmentDetailPage';

export const Route = createFileRoute('/_app/appointments/$appointmentId')({
  component: AppointmentDetailRoute,
});

function AppointmentDetailRoute() {
  const { appointmentId } = Route.useParams();
  return <AppointmentDetailPage appointmentId={appointmentId} />;
}
