/** Public API severity strings (OperationalAreaSeverity.ToString()). */
export type AffectedAreaSeverity = 'Low' | 'Medium' | 'High' | 'Critical';

export const affectedAreaSeverityOptions: AffectedAreaSeverity[] = [
  'Low',
  'Medium',
  'High',
  'Critical',
];

export const affectedAreaSeverityLabels: Record<AffectedAreaSeverity, string> = {
  Low: 'Low',
  Medium: 'Medium',
  High: 'High',
  Critical: 'Critical',
};

/** Approved alert palette (CSS variables where available). */
export const affectedAreaSeverityColors: Record<AffectedAreaSeverity, string> = {
  Critical: 'var(--critical)',
  High: '#d00000',
  Medium: 'var(--warning)',
  Low: 'var(--accent-periwinkle)',
};

export function normalizeAffectedAreaSeverity(
  value: string,
): AffectedAreaSeverity {
  const match = affectedAreaSeverityOptions.find(
    (option) => option.toLowerCase() === value.toLowerCase(),
  );
  return match ?? 'Medium';
}

export function affectedAreaFillOpacity(severity: AffectedAreaSeverity): number {
  switch (severity) {
    case 'Critical':
      return 0.35;
    case 'High':
      return 0.28;
    case 'Medium':
      return 0.22;
    default:
      return 0.18;
  }
}