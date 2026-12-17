import { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { Link, useNavigate } from '@tanstack/react-router';
import { useAuth, type LoginRequest } from '../../features/auth';
import { Alert, Button, Field, Icon, Input, Logo } from '../../components/ui';

export function LoginPage() {
  const { login, session } = useAuth();
  const navigate = useNavigate();
  const [showPassword, setShowPassword] = useState(false);
  const {
    register,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<LoginRequest>({
    defaultValues: { email: '', password: '' },
  });

  useEffect(() => {
    if (session) void navigate({ to: '/dashboard' });
  }, [session, navigate]);

  const onSubmit = handleSubmit(async (values) => {
    try {
      await login(values);
      await navigate({ to: '/dashboard' });
    } catch (error) {
      setError('root', {
        message: error instanceof Error ? error.message : 'No se pudo iniciar sesión.',
      });
    }
  });

  return (
    <div className="grid min-h-dvh bg-canvas lg:grid-cols-[1.1fr_0.9fr]">
      <section className="relative hidden overflow-hidden bg-ink px-10 py-12 text-white lg:flex lg:flex-col">
        <div className="relative z-10 flex items-center justify-between">
          <span className="flex flex-col leading-none">
            <span className="font-display text-xl font-medium tracking-[0.06em] text-white">
              JORGE ÁVALOS
            </span>
            <span className="mt-0.5 text-[9px] font-semibold uppercase tracking-[0.26em] text-accent">
              Hair &amp; Beauty
            </span>
          </span>
          <span className="rounded-full border border-white/20 px-3 py-1 text-[10px] font-semibold uppercase tracking-[0.16em] text-white/60">
            Panel del salón
          </span>
        </div>

        <div className="relative z-10 my-auto max-w-lg">
          <p className="text-[11px] font-semibold uppercase tracking-[0.22em] text-accent">25 de Mayo 412 · San Miguel de Tucumán</p>
          <h1 className="mt-4 font-display text-5xl leading-[1.05] tracking-tight text-balance">
            La agenda del salón, sin vueltas.
          </h1>
          <p className="mt-6 max-w-md text-base leading-relaxed text-white/65">
            Turnos, clientes y equipo en una vista clara para que el día empiece ordenado.
          </p>
          <div className="mt-10 flex items-center gap-3 text-sm text-white/55">
            <span className="flex size-8 items-center justify-center rounded-full border border-white/15 text-accent">
              <Icon name="scissors" size={15} />
            </span>
            Salón Oficial L&apos;Oréal Professionnel · 40 años de trayectoria.
          </div>
        </div>

        <p className="relative z-10 text-xs text-white/40">Gestión con PeluAR · Reservas online</p>

        <div className="pointer-events-none absolute -right-24 top-24 size-80 rounded-full border border-white/10" />
        <div className="pointer-events-none absolute -right-8 top-40 size-52 rounded-full bg-brand/25 blur-3xl" />
        <div className="pointer-events-none absolute -bottom-24 -left-20 size-80 rounded-full border border-white/10" />
      </section>

      <section className="flex min-h-dvh flex-col px-5 py-6 sm:px-8">
        <div className="flex items-center justify-between">
          <Logo />
          <Link to="/" className="inline-flex items-center gap-1.5 text-xs font-semibold text-muted transition-colors hover:text-ink">
            <Icon name="chevron-left" size={14} />
            Volver
          </Link>
        </div>

        <div className="my-auto w-full max-w-sm self-center py-10">
          <p className="text-[11px] font-semibold uppercase tracking-[0.2em] text-brand">Acceso del salón</p>
          <h2 className="mt-2 font-display text-3xl tracking-tight text-ink">Ingresá al panel</h2>
          <p className="mt-2 text-sm leading-relaxed text-muted">Usá la cuenta de administración del salón.</p>

          <form className="mt-8 space-y-5" onSubmit={onSubmit} noValidate>
            {errors.root?.message && (
              <Alert tone="error" title="No pudimos ingresar">
                {errors.root.message}
              </Alert>
            )}

            <Field label="Email" htmlFor="email" error={errors.email?.message} required>
              <Input
                id="email"
                type="email"
                autoComplete="email"
                placeholder="admin@peluar.local"
                invalid={Boolean(errors.email)}
                {...register('email', {
                  required: 'Ingresá tu email.',
                  pattern: { value: /^\S+@\S+\.\S+$/, message: 'El email no es válido.' },
                })}
              />
            </Field>

            <Field label="Contraseña" htmlFor="password" error={errors.password?.message} required>
              <div className="relative">
                <Input
                  id="password"
                  type={showPassword ? 'text' : 'password'}
                  autoComplete="current-password"
                  placeholder="Tu contraseña"
                  invalid={Boolean(errors.password)}
                  className="pr-12"
                  {...register('password', { required: 'Ingresá tu contraseña.' })}
                />
                <button
                  type="button"
                  aria-label={showPassword ? 'Ocultar contraseña' : 'Mostrar contraseña'}
                  aria-pressed={showPassword}
                  aria-controls="password"
                  onClick={() => setShowPassword((visible) => !visible)}
                  className="absolute inset-y-0 right-1 flex w-10 items-center justify-center rounded-full text-muted transition-colors hover:text-ink focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand focus-visible:ring-offset-2"
                >
                  <Icon name={showPassword ? 'eye-off' : 'eye'} size={18} />
                </button>
              </div>
            </Field>

            <Button type="submit" size="md" fullWidth loading={isSubmitting}>
              Ingresar
              <Icon name="arrow-right" size={16} />
            </Button>
          </form>

          <p className="mt-8 text-center text-xs leading-relaxed text-muted">
            Acceso exclusivo para el personal del salón.
          </p>
        </div>

        <p className="text-center text-[11px] text-muted/70">Jorge Ávalos · Gestión con PeluAR</p>
      </section>
    </div>
  );
}
