import { useBranchSelection, BranchSelectionProvider } from '../BranchSelectionContext';
import { BranchSelector } from '../BranchSelector';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';

const mocks = vi.hoisted(() => ({
  branches: [
    { id: 'branch-1', name: 'Casa Central' },
    { id: 'branch-2', name: 'Casa Anexo' },
  ],
}));

vi.mock('../branches-service', () => ({
  listBranches: () => Promise.resolve(mocks.branches),
}));

vi.mock('../../auth', () => ({
  getStoredSession: () => ({ tenantId: 'tenant-1' }),
}));

function ActiveBranchName() {
  const { branch } = useBranchSelection();
  return <p data-testid="active-branch">{branch?.name}</p>;
}

function BranchSettings() {
  return (
    <BranchSelectionProvider>
      <BranchSelector />
      <ActiveBranchName />
    </BranchSelectionProvider>
  );
}

describe('BranchSelectionProvider', () => {
  beforeEach(() => {
    localStorage.clear();
  });

  it('shares the selected branch and restores it for the tenant after remounting', async () => {
    const user = userEvent.setup();
    const firstView = render(<BranchSettings />);
    const selector = await screen.findByRole('combobox', { name: 'Sucursal activa' });

    await user.selectOptions(selector, 'branch-2');
    expect(screen.getByTestId('active-branch')).toHaveTextContent('Casa Anexo');
    expect(localStorage.getItem('peluar:last-branch:tenant-1')).toBe('branch-2');

    firstView.unmount();
    render(<BranchSettings />);

    expect(await screen.findByRole('combobox', { name: 'Sucursal activa' })).toHaveValue('branch-2');
    expect(screen.getByTestId('active-branch')).toHaveTextContent('Casa Anexo');
  });
});
