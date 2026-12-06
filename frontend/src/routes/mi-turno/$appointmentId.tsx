import { createFileRoute } from '@tanstack/react-router';
import { ManageAppointmentPage } from '../../app/pages/ManageAppointmentPage';

export const Route = createFileRoute('/mi-turno/$appointmentId')({
  component: ManageAppointmentRoute,
});

function ManageAppointmentRoute() {
  const { appointmentId } = Route.useParams();
  return <ManageAppointmentPage appointmentId={appointmentId} />;
}
