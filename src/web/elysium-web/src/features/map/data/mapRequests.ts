import type { AssistanceRequest } from '../../assistance/types';
import { ongoingStatuses } from '../../assistance/types';
import type { LatLng } from '../geo';

export interface SupportRequestMarker {
  id: string;
  title: string;
  status: AssistanceRequest['status'];
  category: AssistanceRequest['category'];
  detail: string;
  latitude: number;
  longitude: number;
}

/**
 * Stable relative offsets (degrees) so request pins sit near the user without
 * inventing absolute city coordinates. Indexed by request order.
 */
const REQUEST_OFFSETS: Array<{ offsetLatitude: number; offsetLongitude: number }> = [
  { offsetLatitude: 0.012, offsetLongitude: -0.018 },
  { offsetLatitude: -0.008, offsetLongitude: 0.022 },
  { offsetLatitude: 0.018, offsetLongitude: 0.014 },
  { offsetLatitude: -0.015, offsetLongitude: -0.01 },
  { offsetLatitude: 0.004, offsetLongitude: 0.028 },
  { offsetLatitude: -0.022, offsetLongitude: 0.006 },
];

/** Place ongoing assistance requests around the map origin. */
export function resolveSupportRequestMarkers(
  origin: LatLng,
  requests: AssistanceRequest[],
): SupportRequestMarker[] {
  const ongoing = requests.filter((request) =>
    ongoingStatuses.includes(request.status),
  );

  return ongoing.map((request, index) => {
    const offset =
      REQUEST_OFFSETS[index % REQUEST_OFFSETS.length] ?? REQUEST_OFFSETS[0];

    return {
      id: request.id,
      title: request.title,
      status: request.status,
      category: request.category,
      detail: request.locationNote || request.nextStep,
      latitude: origin.latitude + offset.offsetLatitude,
      longitude: origin.longitude + offset.offsetLongitude,
    };
  });
}
