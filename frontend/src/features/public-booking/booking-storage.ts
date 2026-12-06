const PHONE_KEY_PREFIX = 'peluar.public.phone.';
const LAST_BOOKING_KEY = 'peluar.public.last-booking';

export interface LastBooking {
  id: string;
  clientName: string;
  startAt: string;
}

export function rememberBookingPhone(id: string, phone: string): void {
  sessionStorage.setItem(`${PHONE_KEY_PREFIX}${id}`, phone);
}

export function getRememberedBookingPhone(id: string): string | null {
  return sessionStorage.getItem(`${PHONE_KEY_PREFIX}${id}`);
}

export function forgetBookingPhone(id: string): void {
  sessionStorage.removeItem(`${PHONE_KEY_PREFIX}${id}`);
}

export function saveLastBooking(booking: LastBooking): void {
  localStorage.setItem(LAST_BOOKING_KEY, JSON.stringify(booking));
}

export function getLastBooking(): LastBooking | null {
  const raw = localStorage.getItem(LAST_BOOKING_KEY);
  if (!raw) return null;
  try {
    return JSON.parse(raw) as LastBooking;
  } catch {
    return null;
  }
}

export function clearLastBooking(): void {
  localStorage.removeItem(LAST_BOOKING_KEY);
}
