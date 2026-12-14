import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';
import { HolidayCalendar } from '../HolidayCalendar';

describe('HolidayCalendar', () => {
  it('marks national holidays unavailable but permits bridge days', async () => {
    const user = userEvent.setup();
    const onChange = vi.fn();
    render(<HolidayCalendar value="2026-05-20" minimum="2026-05-01" onChange={onChange} onYearChange={vi.fn()} holidays={[
      { date: '2026-05-25', name: 'Revolución de Mayo', type: 'inamovible' },
      { date: '2026-05-26', name: 'Día puente', type: 'puente' },
    ]} />);

    const holiday = screen.getByRole('button', { name: /25 de mayo de 2026, feriado: revolución de mayo, no disponible/i });
    const bridge = screen.getByRole('button', { name: /26 de mayo de 2026/i });
    expect(holiday).toBeDisabled();
    expect(bridge).toBeEnabled();
    await user.click(bridge);
    expect(onChange).toHaveBeenCalledWith('2026-05-26');
  });
});
