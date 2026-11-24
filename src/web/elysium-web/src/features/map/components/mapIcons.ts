import L from 'leaflet';

import type { MapKind } from '../data/mapLocations';
import { kindMeta, mapCategoryColors } from '../data/mapLocations';

const iconCache = new Map<string, L.DivIcon>();

const kindGlyph: Record<MapKind, string> = {
  shelter: '⌂',
  medical: '+',
  resource: '▣',
  volunteer: '☰',
};

function pinHtml(color: string, glyph: string, size: number, active: boolean) {
  return `
    <div style="
      width:${size}px;
      height:${size}px;
      border-radius:50%;
      background:${color};
      border:3px solid var(--panel-bg);
      box-shadow:${
        active
          ? `0 0 0 4px ${color}55, 0 8px 18px rgba(20,43,69,0.28)`
          : '0 6px 14px rgba(20,43,69,0.2)'
      };
      color:#fff;
      display:grid;
      place-items:center;
      font-size:${active ? 17 : 14}px;
      font-weight:700;
      line-height:1;
      position:relative;
    ">
      <span aria-hidden="true">${glyph}</span>
      <span style="
        position:absolute;
        bottom:-6px;
        left:50%;
        width:9px;
        height:9px;
        background:${color};
        border-right:2px solid var(--panel-bg);
        border-bottom:2px solid var(--panel-bg);
        transform:translateX(-50%) rotate(45deg);
      "></span>
    </div>
  `;
}

function cachedDivIcon(
  key: string,
  color: string,
  glyph: string,
  active: boolean,
) {
  const cached = iconCache.get(key);
  if (cached) {
    return cached;
  }

  const size = active ? 42 : 34;
  const icon = L.divIcon({
    className: 'elysium-facility-marker',
    iconSize: [size, size + 8],
    iconAnchor: [size / 2, size],
    popupAnchor: [0, -size + 4],
    html: pinHtml(color, glyph, size, active),
  });

  iconCache.set(key, icon);
  return icon;
}

export function facilityIcon(kind: MapKind, active: boolean) {
  const color = kindMeta[kind].color;
  return cachedDivIcon(`facility:${kind}:${active ? 1 : 0}`, color, kindGlyph[kind], active);
}

export function requestIcon(active: boolean) {
  return cachedDivIcon(
    `request:${active ? 1 : 0}`,
    mapCategoryColors.request,
    '!',
    active,
  );
}

export function userLocationIcon() {
  return cachedDivIcon('user', '#347CC7', '•', false);
}
