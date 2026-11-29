export interface PublicAffectedArea {
  id: string;
  incidentId: string;
  title: string;
  description: string;
  severity: string;
  latitude: number;
  longitude: number;
  radiusMetres: number;
}