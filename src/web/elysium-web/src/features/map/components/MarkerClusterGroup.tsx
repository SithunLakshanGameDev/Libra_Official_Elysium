import {
  createLayerComponent,
  extendContext,
} from '@react-leaflet/core';
import type { LayerProps } from '@react-leaflet/core';
import L from 'leaflet';
import type { ReactNode } from 'react';

import 'leaflet.markercluster';
import 'leaflet.markercluster/dist/MarkerCluster.css';
import 'leaflet.markercluster/dist/MarkerCluster.Default.css';

type MarkerClusterGroupProps = LayerProps & {
  children?: ReactNode;
  maxClusterRadius?: number;
  disableClusteringAtZoom?: number;
  showCoverageOnHover?: boolean;
  spiderfyOnMaxZoom?: boolean;
};

/**
 * Cluster layer that becomes the react-leaflet layer container so child
 * Markers attach to the cluster group instead of the map root.
 */
export const MarkerClusterGroup = createLayerComponent<
  L.MarkerClusterGroup,
  MarkerClusterGroupProps
>(function createMarkerClusterGroup(
  {
    maxClusterRadius = 56,
    disableClusteringAtZoom = 15,
    showCoverageOnHover = false,
    spiderfyOnMaxZoom = true,
  },
  context,
) {
  const instance = L.markerClusterGroup({
    maxClusterRadius,
    disableClusteringAtZoom,
    showCoverageOnHover,
    spiderfyOnMaxZoom,
  });

  return {
    instance,
    context: extendContext(context, { layerContainer: instance }),
  };
});
