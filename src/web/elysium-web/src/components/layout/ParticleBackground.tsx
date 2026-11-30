import { useEffect, useRef } from 'react';

import { Box } from '@mui/material';

type Particle = {
  x: number;
  y: number;
  vx: number;
  vy: number;
  radius: number;
  alpha: number;
  color: string;
};

const COLORS = [
  'rgba(14, 116, 144, 0.55)', // teal
  'rgba(56, 189, 248, 0.45)', // ice
  'rgba(99, 102, 241, 0.40)', // periwinkle
  'rgba(59, 130, 196, 0.40)', // blue
];

const LINK_DISTANCE = 110;
const LINK_DISTANCE_SQ = LINK_DISTANCE * LINK_DISTANCE;
const PARTICLE_DENSITY = 22000; // px² per particle
const MAX_PARTICLES = 40;
const MIN_PARTICLES = 16;
const LINK_MIN_WIDTH = 700;

function createParticle(width: number, height: number): Particle {
  const speed = 0.15 + Math.random() * 0.35;
  const angle = Math.random() * Math.PI * 2;

  return {
    x: Math.random() * width,
    y: Math.random() * height,
    vx: Math.cos(angle) * speed,
    vy: Math.sin(angle) * speed,
    radius: 1 + Math.random() * 1.8,
    alpha: 0.35 + Math.random() * 0.45,
    color: COLORS[Math.floor(Math.random() * COLORS.length)]!,
  };
}

/**
 * Soft floating particle field for the app canvas.
 * Respects prefers-reduced-motion and stays behind interactive UI.
 */
export function ParticleBackground() {
  const canvasRef = useRef<HTMLCanvasElement>(null);

  useEffect(() => {
    const canvas = canvasRef.current;
    if (!canvas) return;

    const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)');
    if (reducedMotion.matches) return;

    const ctx = canvas.getContext('2d', { alpha: true });
    if (!ctx) return;

    let particles: Particle[] = [];
    let animationId = 0;
    let running = true;
    let width = 0;
    let height = 0;
    let dpr = 1;
    let frame = 0;

    const resize = () => {
      dpr = Math.min(window.devicePixelRatio || 1, 1.5);
      width = window.innerWidth;
      height = window.innerHeight;
      canvas.width = Math.floor(width * dpr);
      canvas.height = Math.floor(height * dpr);
      canvas.style.width = `${width}px`;
      canvas.style.height = `${height}px`;
      ctx.setTransform(dpr, 0, 0, dpr, 0, 0);

      const count = Math.min(
        MAX_PARTICLES,
        Math.max(MIN_PARTICLES, Math.floor((width * height) / PARTICLE_DENSITY)),
      );

      if (particles.length === 0) {
        particles = Array.from({ length: count }, () => createParticle(width, height));
      } else if (particles.length < count) {
        while (particles.length < count) {
          particles.push(createParticle(width, height));
        }
      } else if (particles.length > count) {
        particles.length = count;
      }
    };

    const draw = () => {
      if (!running) return;

      // Skip work while theme CSS vars are snapping.
      if (document.documentElement.classList.contains('theme-switching')) {
        animationId = window.requestAnimationFrame(draw);
        return;
      }

      frame += 1;
      ctx.clearRect(0, 0, width, height);

      for (let i = 0; i < particles.length; i += 1) {
        const p = particles[i]!;
        p.x += p.vx;
        p.y += p.vy;

        if (p.x < -20) p.x = width + 20;
        else if (p.x > width + 20) p.x = -20;
        if (p.y < -20) p.y = height + 20;
        else if (p.y > height + 20) p.y = -20;

        ctx.beginPath();
        ctx.arc(p.x, p.y, p.radius, 0, Math.PI * 2);
        ctx.fillStyle = p.color;
        ctx.globalAlpha = p.alpha;
        ctx.fill();
      }

      ctx.globalAlpha = 1;

      // Draw links every other frame, and only on wider viewports.
      if (width >= LINK_MIN_WIDTH && frame % 2 === 0) {
        ctx.lineWidth = 0.8;

        for (let i = 0; i < particles.length; i += 1) {
          const a = particles[i]!;
          for (let j = i + 1; j < particles.length; j += 1) {
            const b = particles[j]!;
            const dx = a.x - b.x;
            const dy = a.y - b.y;
            const distSq = dx * dx + dy * dy;

            if (distSq < LINK_DISTANCE_SQ) {
              const dist = Math.sqrt(distSq);
              const opacity = (1 - dist / LINK_DISTANCE) * 0.18;
              ctx.strokeStyle = `rgba(14, 116, 144, ${opacity})`;
              ctx.beginPath();
              ctx.moveTo(a.x, a.y);
              ctx.lineTo(b.x, b.y);
              ctx.stroke();
            }
          }
        }
      }

      animationId = window.requestAnimationFrame(draw);
    };

    const onVisibility = () => {
      if (document.hidden) {
        running = false;
        window.cancelAnimationFrame(animationId);
      } else if (!running) {
        running = true;
        animationId = window.requestAnimationFrame(draw);
      }
    };

    const onMotionChange = () => {
      if (reducedMotion.matches) {
        running = false;
        window.cancelAnimationFrame(animationId);
        ctx.clearRect(0, 0, width, height);
      }
    };

    resize();
    draw();

    window.addEventListener('resize', resize);
    document.addEventListener('visibilitychange', onVisibility);
    reducedMotion.addEventListener('change', onMotionChange);

    return () => {
      running = false;
      window.cancelAnimationFrame(animationId);
      window.removeEventListener('resize', resize);
      document.removeEventListener('visibilitychange', onVisibility);
      reducedMotion.removeEventListener('change', onMotionChange);
    };
  }, []);

  return (
    <Box
      aria-hidden="true"
      sx={{
        position: 'fixed',
        inset: 0,
        zIndex: 0,
        pointerEvents: 'none',
        overflow: 'hidden',
      }}
    >
      <Box
        component="canvas"
        ref={canvasRef}
        sx={{
          display: 'block',
          width: '100%',
          height: '100%',
        }}
      />
    </Box>
  );
}
