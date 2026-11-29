import { useMemo, useState } from 'react';

import {
  Box,
  Button,
  FormControl,
  FormControlLabel,
  InputLabel,
  MenuItem,
  Select,
  Switch,
  TextField,
  ToggleButton,
  ToggleButtonGroup,
  Typography,
} from '@mui/material';
import { Circle, MapContainer, TileLayer } from 'react-leaflet';

import { primaryButtonSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import {
  affectedAreaFillOpacity,
  affectedAreaSeverityColors,
  affectedAreaSeverityLabels,
  affectedAreaSeverityOptions,
  type AffectedAreaSeverity,
} from '../affectedAreaStyles';
import { radiusToMetres, type RadiusUnit } from '../geo';
import { LocationPicker, type PickedLocation } from './LocationPicker';

export interface AffectedAreaSavePayload {
  title: string;
  description: string;
  severity: AffectedAreaSeverity;
  latitude: number;
  longitude: number;
  radiusMetres: number;
  isPublic: boolean;
}

interface AffectedAreaEditorProps {
  onSave: (payload: AffectedAreaSavePayload) => void | Promise<void>;
  saving?: boolean;
  initial?: Partial<AffectedAreaSavePayload>;
}

export function AffectedAreaEditor({
  onSave,
  saving = false,
  initial,
}: AffectedAreaEditorProps) {
  const [title, setTitle] = useState(initial?.title ?? '');
  const [description, setDescription] = useState(initial?.description ?? '');
  const [severity, setSeverity] = useState<AffectedAreaSeverity>(
    initial?.severity ?? 'Medium',
  );
  const [radiusUnit, setRadiusUnit] = useState<RadiusUnit>('km');
  const [radiusValue, setRadiusValue] = useState(() => {
    if (initial?.radiusMetres) {
      return initial.radiusMetres >= 1000
        ? initial.radiusMetres / 1000
        : initial.radiusMetres;
    }
    return 2;
  });
  const [isPublic, setIsPublic] = useState(initial?.isPublic ?? true);
  const [location, setLocation] = useState<PickedLocation | null>(
    initial?.latitude != null && initial?.longitude != null
      ? {
          lat: initial.latitude,
          lng: initial.longitude,
        }
      : null,
  );
  const [formError, setFormError] = useState<string | null>(null);

  const radiusMetres = useMemo(
    () => radiusToMetres(Number(radiusValue), radiusUnit),
    [radiusUnit, radiusValue],
  );

  const severityColor = affectedAreaSeverityColors[severity];

  async function handleSubmit() {
    if (!title.trim()) {
      setFormError('Title is required.');
      return;
    }

    if (!location) {
      setFormError('Choose a centre point on the map.');
      return;
    }

    if (radiusMetres <= 0) {
      setFormError('Radius must be greater than zero.');
      return;
    }

    setFormError(null);

    await onSave({
      title: title.trim(),
      description: description.trim(),
      severity,
      latitude: location.lat,
      longitude: location.lng,
      radiusMetres,
      isPublic,
    });
  }

  return (
    <Box
      sx={{
        display: 'grid',
        gap: 2,
      }}
    >
      <TextField
        label="Title"
        value={title}
        onChange={(event) => setTitle(event.target.value)}
        required
        fullWidth
      />

      <TextField
        label="Description"
        value={description}
        onChange={(event) => setDescription(event.target.value)}
        fullWidth
        multiline
        minRows={2}
      />

      <FormControl fullWidth size="small">
        <InputLabel id="affected-severity-label">Severity</InputLabel>
        <Select
          labelId="affected-severity-label"
          label="Severity"
          value={severity}
          onChange={(event) =>
            setSeverity(event.target.value as AffectedAreaSeverity)
          }
        >
          {affectedAreaSeverityOptions.map((option) => (
            <MenuItem key={option} value={option}>
              {affectedAreaSeverityLabels[option]}
            </MenuItem>
          ))}
        </Select>
      </FormControl>

      <LocationPicker value={location} onChange={setLocation} height={220} />

      {location && radiusMetres > 0 ? (
        <Box
          sx={{
            height: 180,
            borderRadius: '14px',
            overflow: 'hidden',
            border: `1px solid ${themeTokens.color.line.subtle}`,
            '& .leaflet-container': { width: '100%', height: '100%' },
          }}
        >
          <MapContainer
            center={[location.lat, location.lng]}
            zoom={12}
            dragging={false}
            scrollWheelZoom={false}
            doubleClickZoom={false}
            style={{ width: '100%', height: '100%' }}
          >
            <TileLayer url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png" />
            <Circle
              center={[location.lat, location.lng]}
              radius={radiusMetres}
              pathOptions={{
                color: severityColor,
                weight: 2,
                fillColor: severityColor,
                fillOpacity: affectedAreaFillOpacity(severity),
              }}
            />
          </MapContainer>
        </Box>
      ) : null}

      <Box
        sx={{
          display: 'flex',
          flexWrap: 'wrap',
          alignItems: 'center',
          gap: 1.5,
        }}
      >
        <TextField
          label="Radius"
          type="number"
          size="small"
          value={radiusValue}
          onChange={(event) => setRadiusValue(Number(event.target.value))}
          slotProps={{ htmlInput: { min: 0, step: radiusUnit === 'km' ? 0.1 : 50 } }}
          sx={{ width: 140 }}
        />
        <ToggleButtonGroup
          exclusive
          size="small"
          value={radiusUnit}
          onChange={(_, next: RadiusUnit | null) => {
            if (next) {
              setRadiusUnit(next);
            }
          }}
          aria-label="Radius unit"
        >
          <ToggleButton value="m">m</ToggleButton>
          <ToggleButton value="km">km</ToggleButton>
        </ToggleButtonGroup>
        <Typography sx={{ fontSize: '0.78rem', color: themeTokens.color.ink[600] }}>
          {radiusMetres.toLocaleString()} m on the ground
        </Typography>
      </Box>

      <FormControlLabel
        label="Visible on public map"
        control={
          <Switch
            checked={isPublic}
            onChange={(_, checked) => setIsPublic(checked)}
          />
        }
      />

      {formError ? (
        <Typography role="alert" sx={{ color: 'var(--critical)', fontSize: '0.84rem' }}>
          {formError}
        </Typography>
      ) : null}

      <Button
        type="button"
        variant="contained"
        disabled={saving}
        onClick={() => void handleSubmit()}
        sx={primaryButtonSx}
      >
        {saving ? 'Saving…' : 'Save affected area'}
      </Button>
    </Box>
  );
}