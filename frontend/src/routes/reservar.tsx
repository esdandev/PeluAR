import { createFileRoute } from '@tanstack/react-router';
import { BookingPage } from '../app/pages/BookingPage';

export const Route = createFileRoute('/reservar')({
  component: BookingPage,
});
