import { useCallback, useEffect, useState } from 'react';
import { getAppointmentSummary, listAppointments } from './appointments-service';
import type { Appointment, AppointmentSummary } from './types';
import { listBranches as fetchBranches, type Branch } from '../branches';

interface AsyncState<T> {
  data: T;
  loading: boolean;
  error: string | null;
  reload: () => void;
}

function errorMessage(error: unknown, fallback: string): string {
  return error instanceof Error ? error.message : fallback;
}

export function useBranches(): AsyncState<Branch[]> {
  const [branches, setBranches] = useState<Branch[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [version, setVersion] = useState(0);

  useEffect(() => {
    let active = true;
    setLoading(true);
    setError(null);

    fetchBranches()
      .then((data) => {
        if (active) setBranches(data);
      })
      .catch((cause: unknown) => {
        if (active) setError(errorMessage(cause, 'No se pudieron cargar las sucursales.'));
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, [version]);

  const reload = useCallback(() => setVersion((value) => value + 1), []);
  return { data: branches, loading, error, reload };
}

export function useAgenda(branchId: string, date: string): AsyncState<Appointment[]> {
  const [appointments, setAppointments] = useState<Appointment[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [version, setVersion] = useState(0);

  useEffect(() => {
    if (!branchId || !date) {
      setAppointments([]);
      setLoading(false);
      return;
    }

    let active = true;
    setLoading(true);
    setError(null);

    listAppointments({ branchId, date })
      .then((data) => {
        if (active) setAppointments(data);
      })
      .catch((cause: unknown) => {
        if (active) setError(errorMessage(cause, 'No se pudo cargar la agenda.'));
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, [branchId, date, version]);

  const reload = useCallback(() => setVersion((value) => value + 1), []);
  return { data: appointments, loading, error, reload };
}

export function useAgendaSummary(branchId: string, date: string): AsyncState<AppointmentSummary | null> {
  const [summary, setSummary] = useState<AppointmentSummary | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [version, setVersion] = useState(0);

  useEffect(() => {
    if (!branchId || !date) {
      setSummary(null);
      setLoading(false);
      return;
    }

    let active = true;
    setLoading(true);
    setError(null);

    getAppointmentSummary(branchId, date)
      .then((data) => {
        if (active) setSummary(data);
      })
      .catch((cause: unknown) => {
        if (active) setError(errorMessage(cause, 'No se pudo cargar el resumen.'));
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, [branchId, date, version]);

  const reload = useCallback(() => setVersion((value) => value + 1), []);
  return { data: summary, loading, error, reload };
}
