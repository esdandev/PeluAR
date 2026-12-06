export const weekDays = [
  { value: 'Monday', label: 'Lunes' },
  { value: 'Tuesday', label: 'Martes' },
  { value: 'Wednesday', label: 'Miércoles' },
  { value: 'Thursday', label: 'Jueves' },
  { value: 'Friday', label: 'Viernes' },
  { value: 'Saturday', label: 'Sábado' },
  { value: 'Sunday', label: 'Domingo' },
] as const;

export function dayLabel(value: string): string {
  return weekDays.find((day) => day.value === value)?.label ?? value;
}

export function timeOnlyLabel(value: string): string {
  return value.slice(0, 5);
}
