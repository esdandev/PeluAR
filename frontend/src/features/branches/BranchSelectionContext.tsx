import { createContext, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';
import { getStoredSession } from '../auth';
import { listBranches } from './branches-service';
import type { Branch } from './types';

interface BranchSelectionValue {
  branches: Branch[];
  branchId: string;
  branch: Branch | undefined;
  loading: boolean;
  error: string | null;
  setBranchId: (branchId: string) => void;
}

const BranchSelectionContext = createContext<BranchSelectionValue | null>(null);

export function BranchSelectionProvider({ children }: { children: ReactNode }) {
  const storageKey = `peluar:last-branch:${getStoredSession()?.tenantId ?? 'local'}`;
  const [branches, setBranches] = useState<Branch[]>([]);
  const [branchId, setBranchId] = useState('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let active = true;
    setLoading(true);
    setError(null);

    listBranches()
      .then((result) => {
        if (!active) return;
        setBranches(result);
        let saved: string | null = null;
        try { saved = localStorage.getItem(storageKey); } catch { /* Storage may be unavailable. */ }
        setBranchId((current) => result.some((item) => item.id === current)
          ? current
          : result.find((item) => item.id === saved)?.id ?? result[0]?.id ?? '');
      })
      .catch((cause: unknown) => {
        if (active) setError(cause instanceof Error ? cause.message : 'No se pudieron cargar las sucursales.');
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => { active = false; };
  }, [storageKey]);

  useEffect(() => {
    if (!branchId || !branches.some((item) => item.id === branchId)) return;
    try { localStorage.setItem(storageKey, branchId); } catch { /* Storage may be unavailable. */ }
  }, [branchId, branches, storageKey]);

  const value = useMemo(() => ({
    branches,
    branchId,
    branch: branches.find((item) => item.id === branchId),
    loading,
    error,
    setBranchId,
  }), [branches, branchId, loading, error]);

  return <BranchSelectionContext.Provider value={value}>{children}</BranchSelectionContext.Provider>;
}

export function useBranchSelection(): BranchSelectionValue {
  const value = useContext(BranchSelectionContext);
  if (!value) throw new Error('useBranchSelection must be used inside BranchSelectionProvider.');
  return value;
}
