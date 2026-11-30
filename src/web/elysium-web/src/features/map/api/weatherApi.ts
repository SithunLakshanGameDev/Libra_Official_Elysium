import { apiClient } from '../../../api/apiClient';
import { apiEndpoints } from '../../../api/apiEndpoints';
import type { LatLng } from '../geo';

export type RiskLevel = 'low' | 'moderate' | 'high' | 'critical';
export type HazardType = 'flood' | 'landslide' | 'wind' | 'heat' | 'storm';

export interface WeatherCurrent {
  temperatureC: number;
  relativeHumidityPct: number;
  windSpeedKmh: number;
  windGustsKmh: number;
  precipitationMm: number;
  weatherCode: number;
}

export interface WeatherHourlySummary {
  maxPrecipitationMm: number;
  totalPrecipitationMm: number;
  maxWindGustsKmh: number;
  maxPrecipitationProbabilityPct: number;
  maxTemperatureC: number;
}

export interface WeatherPoint {
  latitude: number;
  longitude: number;
  current: WeatherCurrent;
  next24Hours: WeatherHourlySummary;
}

export interface WeatherSnapshot {
  fetchedAt: string;
  centerLatitude: number;
  centerLongitude: number;
  points: WeatherPoint[];
}

export interface RiskArea {
  latitude: number;
  longitude: number;
  radiusMeters: number;
  level: RiskLevel;
  hazard: HazardType;
  reason: string;
  advice: string;
}

export interface WeatherRiskAnalysis {
  generatedAt: string;
  source: 'gemini' | 'rules' | string;
  snapshot: WeatherSnapshot;
  areas: RiskArea[];
}

export async function fetchWeatherRisk(
  position: LatLng,
): Promise<WeatherRiskAnalysis> {
  return apiClient.post(
    apiEndpoints.public.weatherRisk,
    {
      latitude: position.latitude,
      longitude: position.longitude,
    },
  ) as Promise<WeatherRiskAnalysis>;
}

export async function fetchWeatherSnapshot(
  position: LatLng,
): Promise<WeatherSnapshot> {
  const query = new URLSearchParams({
    lat: String(position.latitude),
    lon: String(position.longitude),
  });
  return apiClient.get<WeatherSnapshot>(
    `${apiEndpoints.public.weather}?${query.toString()}`,
  );
}
