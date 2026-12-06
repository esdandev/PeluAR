export const SALON_TIME_ZONE = 'America/Argentina/Buenos_Aires';

export function toSalonDateInput(date: Date = new Date()): string {
  return new Intl.DateTimeFormat('en-CA', {
    timeZone: SALON_TIME_ZONE,
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
  }).format(date);
}

export function formatTime(iso: string): string {
  return new Intl.DateTimeFormat('es-AR', {
    timeZone: SALON_TIME_ZONE,
    hour: '2-digit',
    minute: '2-digit',
    hour12: false,
  }).format(new Date(iso));
}

export function formatLongDate(dateInput: string): string {
  const formatted = new Intl.DateTimeFormat('es-AR', {
    timeZone: SALON_TIME_ZONE,
    weekday: 'long',
    day: 'numeric',
    month: 'long',
  }).format(new Date(`${dateInput}T12:00:00`));

  return formatted.charAt(0).toUpperCase() + formatted.slice(1);
}

export function formatShortDate(dateInput: string): string {
  return new Intl.DateTimeFormat('es-AR', {
    timeZone: SALON_TIME_ZONE,
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
  }).format(new Date(`${dateInput}T12:00:00`));
}

export function addDays(dateInput: string, days: number): string {
  const date = new Date(`${dateInput}T12:00:00`);
  date.setDate(date.getDate() + days);
  return toSalonDateInput(date);
}

export function formatCurrency(value: number): string {
  return new Intl.NumberFormat('es-AR', {
    style: 'currency',
    currency: 'ARS',
    maximumFractionDigits: 0,
  }).format(value);
}

// shortcut: Buenos Aires has no DST; revisit if the salon operates in another zone.
export function salonDateTimeInputToUtc(value: string): string {
  return new Date(`${value}:00-03:00`).toISOString();
}
