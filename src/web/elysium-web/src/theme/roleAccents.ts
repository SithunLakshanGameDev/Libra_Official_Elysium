import type { AppRole } from '../types/roles';

export interface RoleAccent {
  main: string;
  soft: string;
  glow: string;
}

/** Role accents use approved dark/alert palette values only. */
export const roleAccents: Record<AppRole, RoleAccent> = {
  Citizen: {
    main: '#2a6f97',
    soft: '#d7e3fc',
    glow: '#b6ccfe',
  },
  EmergencyCoordinator: {
    main: '#dc2f02',
    soft: '#e2eafc',
    glow: '#f48c06',
  },
  CaseManager: {
    main: '#468faf',
    soft: '#d7e3fc',
    glow: '#61a5c2',
  },
  LogisticsManager: {
    main: '#2c7da0',
    soft: '#d7e3fc',
    glow: '#89c2d9',
  },
  ShelterAdministrator: {
    main: '#01497c',
    soft: '#ccdbfd',
    glow: '#468faf',
  },
  VolunteerCoordinator: {
    main: '#e85d04',
    soft: '#e2eafc',
    glow: '#faa307',
  },
  PartnerOfficer: {
    main: '#61a5c2',
    soft: '#d7e3fc',
    glow: '#89c2d9',
  },
  SystemAdministrator: {
    main: '#9d0208',
    soft: '#e2eafc',
    glow: '#d00000',
  },
};
