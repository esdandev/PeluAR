import { useState } from 'react';
import { Alert, Button, Card, Field, Select, Skeleton } from '../../components/ui';
import { formatLongDate, toSalonDateInput } from '../../lib/dates';
import { useAsyncData } from '../../lib/use-async-data';
import { getNationalHolidays, isBlockedHoliday, type NationalHoliday } from './holidays-service';

export { getNationalHolidays, isBlockedHoliday } from './holidays-service';
export type { NationalHoliday } from './holidays-service';

export function HolidaysSection() {
  const currentYear = Number(toSalonDateInput().slice(0, 4));
  const [year, setYear] = useState(currentYear);
  const holidays = useAsyncData(() => getNationalHolidays(year), [year], [] as NationalHoliday[]);

  return (
    <Card className="space-y-4">
      <div>
        <h2 className="font-display text-xl text-ink">Feriados nacionales</h2>
        <p className="mt-1 text-sm text-muted">Los feriados nacionales no están disponibles para reservar. Fuente: <a href="https://argentinadatos.com" target="_blank" rel="noreferrer" className="font-semibold text-brand underline">ArgentinaDatos</a>.</p>
      </div>
      <Field label="Año" htmlFor="holidays-year">
        <Select id="holidays-year" value={year} onChange={(event) => setYear(Number(event.target.value))}>
          {[currentYear - 1, currentYear, currentYear + 1].map((item) => <option key={item} value={item}>{item}</option>)}
        </Select>
      </Field>
      {holidays.loading ? <Skeleton className="h-28 w-full rounded-2xl" /> : holidays.error ? (
        <Alert tone="error" title="No pudimos cargar los feriados">
          <p>{holidays.error}</p>
          <Button type="button" variant="secondary" size="sm" onClick={holidays.reload}>Reintentar</Button>
        </Alert>
      ) : holidays.data.length === 0 ? (
        <p className="text-sm text-muted">No hay feriados informados para este año.</p>
      ) : (
        <ul className="divide-y divide-line">
          {holidays.data.filter(isBlockedHoliday).map((holiday) => (
            <li key={`${holiday.date}-${holiday.name}`} className="flex flex-wrap justify-between gap-x-4 gap-y-1 py-3 text-sm">
              <span className="font-medium text-ink">{holiday.name}</span>
              <span className="text-muted">{formatLongDate(holiday.date)}</span>
            </li>
          ))}
        </ul>
      )}
    </Card>
  );
}
