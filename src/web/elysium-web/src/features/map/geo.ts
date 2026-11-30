export interface LatLng {
  latitude: number;
  longitude: number;
}

/**
 * Silent technical origin when the browser cannot supply a device location.
 * UI copy should not mention this place name.
 */
export const KANDY_FALLBACK: LatLng = {
  latitude: 7.2906,
  longitude: 80.6337,
};

const EARTH_RADIUS_KM = 6371;

function toRadians(degrees: number) {
  return (degrees * Math.PI) / 180;
}

/** Great-circle distance in kilometres between two WGS84 points. */
export function distanceKmBetween(from: LatLng, to: LatLng): number {
  const lat1 = toRadians(from.latitude);
  const lat2 = toRadians(to.latitude);
  const deltaLat = toRadians(to.latitude - from.latitude);
  const deltaLng = toRadians(to.longitude - from.longitude);

  const a =
    Math.sin(deltaLat / 2) ** 2 +
    Math.cos(lat1) * Math.cos(lat2) * Math.sin(deltaLng / 2) ** 2;

  const c = 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));

  return EARTH_RADIUS_KM * c;
}

export function roundDistanceKm(km: number): number {
  return Math.round(km * 10) / 10;
}

export type RadiusUnit = 'm' | 'km';

/** Convert a user-entered radius value to metres for Leaflet circles. */
export function radiusToMetres(value: number, unit: RadiusUnit): number {
  if (!Number.isFinite(value) || value < 0) {
    return 0;
  }

  const metres = unit === 'km' ? value * 1000 : value;
  return Math.round(metres);
}

/** Display radius in the chosen unit (for form fields). */
export function metresToRadiusValue(metres: number, unit: RadiusUnit): number {
  if (!Number.isFinite(metres) || metres < 0) {
    return 0;
  }

  if (unit === 'km') {
    return Math.round((metres / 1000) * 1000) / 1000;
  }

  return Math.round(metres);
}
