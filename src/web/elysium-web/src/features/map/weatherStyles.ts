import type { HazardType, RiskLevel } from './api/weatherApi';

export const riskLevelColors: Record<RiskLevel, string> = {
  critical: '#9d0208',
  high: '#d00000',
  moderate: '#f48c06',
  low: '#468faf',
};

export const riskLevelLabels: Record<RiskLevel, string> = {
  critical: 'Critical',
  high: 'High',
  moderate: 'Moderate',
  low: 'Low',
};

export const hazardLabels: Record<HazardType, string> = {
  flood: 'Flood',
  landslide: 'Landslide',
  wind: 'Wind',
  heat: 'Heat',
  storm: 'Storm',
};

export function riskLevelRank(level: RiskLevel): number {
  switch (level) {
    case 'critical':
      return 4;
    case 'high':
      return 3;
    case 'moderate':
      return 2;
    default:
      return 1;
  }
}
