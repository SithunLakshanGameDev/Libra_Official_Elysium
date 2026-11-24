import type { AppRole } from '../types/roles';

export interface RoleAccent {
  main: string;
  soft: string;
  glow: string;
}

export const roleAccents: Record<AppRole, RoleAccent> = {
  Citizen: {
    main: '#176B68',
    soft: '#EAF2F1',
    glow: 'rgba(23, 107, 104, 0.28)',
  },

  Coordinator: {
    main: '#142B45',
    soft: '#E8EEF4',
    glow: 'rgba(20, 43, 69, 0.28)',
  },

  ResourceManager: {
    main: '#176B68',
    soft: '#EAF2F1',
    glow: 'rgba(23, 107, 104, 0.28)',
  },

  OperationsOfficer: {
    main: '#347CC7',
    soft: '#E8F1FA',
    glow: 'rgba(52, 124, 199, 0.28)',
  },

  IntelligenceAnalyst: {
    main: '#142B45',
    soft: '#E8EEF4',
    glow: 'rgba(20, 43, 69, 0.28)',
  },

  Administrator: {
    main: '#D99024',
    soft: '#FBF3E6',
    glow: 'rgba(217, 144, 36, 0.28)',
  },
};
