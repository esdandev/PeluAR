export interface EditorialService {
  id: string;
  category: string;
  title: string;
  description: string;
  duration: string;
  priceNote: string;
}

export const SALON_BRAND = {
  name: 'Jorge Ávalos',
  subtitle: 'Hair & Beauty',
  partner: "Salón Oficial L'Oréal Professionnel",
  trajectory: '40 años de trayectoria',
  city: 'San Miguel de Tucumán',
  address: '25 de Mayo 412',
  addressDetail: 'Entre San Juan y Santiago del Estero · Microcentro',
  hours: 'Lunes a Sábados · 09:00 a 21:00 hs',
  closedDay: 'Domingos cerrado',
  whatsappHref: 'https://wa.me/5493814227663?text=Hola%20Jorge%20%C3%81valos%2C%20quisiera%20consultar%20por%20un%20turno.',
  mapsHref: 'https://maps.google.com/?q=25+de+Mayo+412,+San+Miguel+de+Tucum%C3%A1n,+Tucum%C3%A1n',
  lorealLines: ['Vitamino Color', 'Blondifier', 'Pro Longer', 'Silver'],
  services: [
    {
      id: 'editorial-cut',
      category: 'Diseño & Estructura',
      title: 'Corte Editorial & Asesoramiento',
      description: 'Diagnóstico morfológico, lavado ritual y corte de precisión pensado para acompañar la caída natural.',
      duration: '45–60 min',
      priceNote: 'Desde $50.000 ARS',
    },
    {
      id: 'high-color',
      category: 'Colorimetría de Autor',
      title: 'Balayage, Babylights & Iluminación',
      description: 'Diseño de color multidimensional con protección de fibra y matización personalizada L’Oréal Professionnel.',
      duration: '120–180 min',
      priceNote: 'Con diagnóstico previo',
    },
    {
      id: 'loreal-rituals',
      category: 'Salud Capilar',
      title: 'Tratamientos L’Oréal Professionnel',
      description: 'Protocolos intensivos de nutrición, sellado de color o reconstrucción con líneas Vitamino Color, Blondifier y Pro Longer.',
      duration: '45–60 min',
      priceNote: 'Ritual en salón',
    },
    {
      id: 'styling-events',
      category: 'Pasarela & Eventos',
      title: 'Styling, Brushing & Peinados',
      description: 'Acabado editorial, ondas suaves o recogidos de gala con fijación ligera y brillo espejo.',
      duration: '45–60 min',
      priceNote: 'Agenda prioritaria',
    },
  ] satisfies EditorialService[],
} as const;

export function buildServiceWhatsAppHref(serviceTitle: string): string {
  return `https://wa.me/5493814227663?text=${encodeURIComponent(`Hola Jorge Ávalos, quisiera consultar por ${serviceTitle}.`)}`;
}
