import { apiFetch } from '../../lib/api';

export interface NationalHoliday {
  date: string;
  name: string;
  type: string;
}

export function isBlockedHoliday(holiday: NationalHoliday): boolean {
  return holiday.type.toLowerCase() !== 'puente';
}

export function getNationalHolidays(year: number): Promise<NationalHoliday[]> {
  return apiFetch<NationalHoliday[]>(`/api/public/holidays/${year}`, { auth: false });
}
