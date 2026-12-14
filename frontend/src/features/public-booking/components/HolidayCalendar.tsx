import { useEffect, useMemo, useState } from 'react';
import { Icon, cn } from '../../../components/ui';
import { isBlockedHoliday } from '../../holidays';

interface Holiday { date: string; name: string; type: string }

export function HolidayCalendar({ value, minimum, holidays, onChange, onYearChange }: { value: string; minimum: string; holidays: Holiday[]; onChange: (date: string) => void; onYearChange: (year: number) => void }) {
  const [year, setYear] = useState(() => Number(value.slice(0, 4)));
  const [month, setMonth] = useState(() => Number(value.slice(5, 7)) - 1);
  useEffect(() => {
    if (/^\d{4}-\d{2}-\d{2}$/.test(value)) {
      setYear(Number(value.slice(0, 4)));
      setMonth(Number(value.slice(5, 7)) - 1);
    }
  }, [value]);
  const monthTitle = new Intl.DateTimeFormat('es-AR', { month: 'long', year: 'numeric', timeZone: 'UTC' }).format(new Date(Date.UTC(year, month, 1)));
  const firstDay = (new Date(Date.UTC(year, month, 1)).getUTCDay() + 6) % 7;
  const totalDays = new Date(Date.UTC(year, month + 1, 0)).getUTCDate();
  const holidayNames = useMemo(() => new Map(holidays.filter(isBlockedHoliday).map((holiday) => [holiday.date, holiday.name])), [holidays]);

  const changeMonth = (offset: number) => {
    const next = new Date(Date.UTC(year, month + offset, 1));
    setYear(next.getUTCFullYear());
    setMonth(next.getUTCMonth());
    onYearChange(next.getUTCFullYear());
  };

  return (
    <div className="space-y-3 rounded-2xl border border-line bg-canvas/40 p-3">
      <div className="flex items-center justify-between">
        <button type="button" aria-label="Mes anterior" onClick={() => changeMonth(-1)} className="flex size-10 items-center justify-center rounded-full hover:bg-brand-soft/40"><Icon name="chevron-left" /></button>
        <h3 className="text-sm font-semibold capitalize text-ink">{monthTitle}</h3>
        <button type="button" aria-label="Mes siguiente" onClick={() => changeMonth(1)} className="flex size-10 items-center justify-center rounded-full hover:bg-brand-soft/40"><Icon name="chevron-right" /></button>
      </div>
      <div className="grid grid-cols-7 text-center text-xs text-muted" aria-hidden="true">{['L', 'M', 'M', 'J', 'V', 'S', 'D'].map((day, index) => <span key={index}>{day}</span>)}</div>
      <div className="grid grid-cols-7 gap-1">
        {Array.from({ length: firstDay }, (_, index) => <span key={`empty-${index}`} />)}
        {Array.from({ length: totalDays }, (_, index) => {
          const day = index + 1;
          const date = `${year}-${String(month + 1).padStart(2, '0')}-${String(day).padStart(2, '0')}`;
          const holiday = holidayNames.get(date);
          return <button key={date} type="button" disabled={date < minimum || Boolean(holiday)} aria-label={`${day} de ${monthTitle}${holiday ? `, feriado: ${holiday}, no disponible` : ''}`} aria-pressed={date === value} onClick={() => onChange(date)} className={cn('h-10 rounded-xl text-sm font-semibold transition-colors', holiday ? 'bg-brand/15 text-brand line-through' : date === value ? 'bg-brand text-white' : 'text-ink hover:bg-brand-soft/40', date < minimum && !holiday && 'text-muted/50', 'disabled:cursor-not-allowed')}>
            {day}
          </button>;
        })}
      </div>
      <p className="text-xs text-muted"><span className="font-semibold text-brand">Feriado nacional</span> · sin reservas</p>
    </div>
  );
}
