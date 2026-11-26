/** Opens a place search in Google Maps. Uses the place name, so no coordinates are invented. */
export function placeSearchUrl(name: string, district: string) {
  const query = `${name}, ${district} District, Sri Lanka`;

  return `https://www.google.com/maps/search/?api=1&query=${encodeURIComponent(query)}`;
}
