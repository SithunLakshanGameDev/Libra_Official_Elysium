import type { AppRole } from '../types/roles';

export interface RoleAccent {
  main: string;
  soft: string;
  glow: string;
}

export const roleAccents: Record<AppRole, RoleAccent> = {
  Citizen: {
    main: '#E96A91',
    soft: '#FCE7EE',
    glow: 'rgba(233, 106, 145, 0.34)',
  },

  Coordinator: {
    main: '#7067E8',
    soft: '#ECEAFF',
    glow: 'rgba(112, 103, 232, 0.34)',
  },

  ResourceManager: {
    main: '#1EA980',
    soft: '#E3F7F0',
    glow: 'rgba(30, 169, 128, 0.32)',
  },

  OperationsOfficer: {
    main: '#2C83D5',
    soft: '#E5F1FC',
    glow: 'rgba(44, 131, 213, 0.32)',
  },

  IntelligenceAnalyst: {
    main: '#8F62D8',
    soft: '#F0E8FC',
    glow: 'rgba(143, 98, 216, 0.34)',
  },

  Administrator: {
    main: '#D28A24',
    soft: '#FFF1DC',
    glow: 'rgba(210, 138, 36, 0.32)',
  },
};