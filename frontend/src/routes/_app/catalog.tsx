import { createFileRoute } from '@tanstack/react-router';
import { CatalogPage } from '../../app/pages/CatalogPage';

export const Route = createFileRoute('/_app/catalog')({
  component: CatalogPage,
});
