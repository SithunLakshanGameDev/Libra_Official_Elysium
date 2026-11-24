/** Opens a place search in Google Maps by name. */
export function placeSearchUrl(name: string, district: string) {
  const query = `${name}, ${district} District, Sri Lanka`;

  return `https://www.google.com/maps/search/?api=1&query=${encodeURIComponent(query)}`;
}

/** Opens turn-by-turn directions to a lat/lng destination. */
export function directionsToCoordsUrl(latitude: number, longitude: number) {
  return `https://www.google.com/maps/dir/?api=1&destination=${latitude},${longitude}`;
}
