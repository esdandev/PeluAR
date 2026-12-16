import { Select, Skeleton } from '../../components/ui';
import { useBranchSelection } from './BranchSelectionContext';

export function BranchSelector() {
  const { branches, branchId, loading, error, setBranchId } = useBranchSelection();

  if (loading) return <Skeleton className="h-10 w-full" />;
  if (error) return <p className="text-xs text-danger">No pudimos cargar las sucursales.</p>;
  if (branches.length === 0) return <p className="text-xs text-muted">Sin sucursales</p>;
  if (branches.length === 1) return <p className="truncate text-sm font-semibold text-ink">{branches[0].name}</p>;

  return (
    <label className="grid min-w-0 gap-1 text-xs font-medium text-muted">
      Sucursal activa
      <Select aria-label="Sucursal activa" value={branchId} onChange={(event) => setBranchId(event.target.value)}>
        {branches.map((branch) => <option key={branch.id} value={branch.id}>{branch.name}</option>)}
      </Select>
    </label>
  );
}
