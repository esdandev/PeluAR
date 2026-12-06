export function HomePage() {
  return (
    <main className="flex min-h-dvh flex-col items-center justify-center gap-4 bg-slate-950 px-6 text-center text-slate-100">
      <h1 className="text-3xl font-semibold tracking-tight">PeluAR</h1>
      <p className="max-w-sm text-slate-400">
        Gestión de peluquería y reservas online.
      </p>
      <span className="rounded-full border border-slate-700 px-3 py-1 text-xs text-slate-500">
        Frontend base · backend en desarrollo
      </span>
    </main>
  );
}
