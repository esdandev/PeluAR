import { createRootRoute, Outlet } from '@tanstack/react-router';
import { AuthProvider } from '../features/auth';

export const Route = createRootRoute({
  component: RootLayout,
});

function RootLayout() {
  return (
    <AuthProvider>
      <Outlet />
    </AuthProvider>
  );
}
