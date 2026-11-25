import { useEffect, useState } from 'react';

import { KANDY_FALLBACK, type LatLng } from '../geo';

export type UserLocationStatus =
  | 'loading'
  | 'ready'
  | 'denied'
  | 'unavailable';

export interface UserLocationState {
  status: UserLocationStatus;
  /** Device coordinates when ready; otherwise a silent technical fallback. */
  position: LatLng;
  /** True when position came from the device, not the fallback. */
  isDeviceLocation: boolean;
}

export function useUserLocation(): UserLocationState {
  const [status, setStatus] = useState<UserLocationStatus>('loading');
  const [position, setPosition] = useState<LatLng>(KANDY_FALLBACK);

  useEffect(() => {
    const geolocation = navigator.geolocation;

    if (!geolocation?.watchPosition) {
      setStatus('unavailable');
      setPosition(KANDY_FALLBACK);
      return;
    }

    const watchId = geolocation.watchPosition(
      (result) => {
        setPosition({
          latitude: result.coords.latitude,
          longitude: result.coords.longitude,
        });
        setStatus('ready');
      },
      (error) => {
        setPosition(KANDY_FALLBACK);
        setStatus(
          error.code === error.PERMISSION_DENIED ? 'denied' : 'unavailable',
        );
      },
      {
        enableHighAccuracy: true,
        maximumAge: 30_000,
        timeout: 15_000,
      },
    );

    return () => {
      geolocation.clearWatch?.(watchId);
    };
  }, []);

  return {
    status,
    position,
    isDeviceLocation: status === 'ready',
  };
}
