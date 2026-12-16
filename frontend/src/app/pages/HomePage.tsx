import { PublicShell } from '../../components/layout';
import { HeroSection, LocationSection, SalonExperience, ServicesShowcase } from '../../features/salon-brand';

export function HomePage() {
  return (
    <PublicShell>
      <HeroSection />
      <ServicesShowcase />
      <SalonExperience />
      <LocationSection />
    </PublicShell>
  );
}
