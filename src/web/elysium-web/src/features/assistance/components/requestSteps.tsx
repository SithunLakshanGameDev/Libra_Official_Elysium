import { Check, CircleAlert, Info } from 'lucide-react';
import {
  Box,
  Button,
  Checkbox,
  FormControlLabel,
  TextField,
  Typography,
} from '@mui/material';

import { AccentIcon } from '../../../components/page/Badges';
import { themeTokens } from '../../../theme/tokens';
import {
  districts,
  helpCategories,
  helpCategoryById,
} from '../../shared/categories';
import { needLabels, urgencyMeta } from '../statusMeta';
import type { HelpCategoryId } from '../../shared/categories';
import type { RequestUrgency, SpecialNeed } from '../types';
import { ChoiceCard } from './ChoiceCard';

export interface RequestForm {
  categories: HelpCategoryId[];
  urgency: RequestUrgency;
  description: string;
  people: string;
  district: string;
  locationNote: string;
  phone: string;
  needs: SpecialNeed[];
  consent: boolean;
  attachmentNames: string[];
}

export const emptyForm: RequestForm = {
  categories: [],
  urgency: 'routine',
  description: '',
  people: '1',
  district: '',
  locationNote: '',
  phone: '',
  needs: [],
  consent: false,
  attachmentNames: [],
};

type Errors = Record<string, string>;

interface StepProps {
  form: RequestForm;
  errors: Errors;
  onChange: (patch: Partial<RequestForm>) => void;
}

const fieldsetReset = {
  m: 0,
  p: 0,
  minWidth: 0,
  border: 0,
} as const;

const legendSx = {
  p: 0,
  mb: 1.5,
  color: themeTokens.color.ink[950],
  fontSize: '1.05rem',
  fontWeight: 750,
} as const;

export function NeedStep({ form, errors, onChange }: StepProps) {
  const toggleCategory = (categoryId: HelpCategoryId) =>
    onChange({
      categories: form.categories.includes(categoryId)
        ? form.categories.filter((id) => id !== categoryId)
        : [...form.categories, categoryId],
    });

  return (
    <Box component="fieldset" sx={fieldsetReset}>
      <Typography component="legend" sx={legendSx}>
        What kind of help do you need?
      </Typography>

      <Typography
        sx={{
          mt: -0.75,
          mb: 2,
          color: themeTokens.color.ink[600],
          fontSize: '0.84rem',
        }}
      >
        Choose one or more options. You can add more detail in the next step.
      </Typography>

      <Box
        sx={{
          display: 'grid',
          gridTemplateColumns:
            'repeat(auto-fit, minmax(min(100%, 170px), 1fr))',
          gap: 1.5,
        }}
      >
        {helpCategories.map((category) => {
          const checked = form.categories.includes(category.id);

          return (
            <ChoiceCard
              key={category.id}
              type="checkbox"
              name="categories"
              value={category.id}
              checked={checked}
              onChange={() => toggleCategory(category.id)}
            >
              <Box
                sx={{
                  display: 'grid',
                  justifyItems: 'center',
                  gap: 1,
                  width: '100%',
                  px: 1.5,
                  py: 2,
                  textAlign: 'center',
                }}
              >
                <AccentIcon tone={category.tone} size={52}>
                  {category.icon}
                </AccentIcon>

                <Typography
                  sx={{
                    color: themeTokens.color.ink[950],
                    fontSize: '0.9rem',
                    fontWeight: 700,
                  }}
                >
                  {category.label}
                </Typography>

                <Typography
                  sx={{
                    color: themeTokens.color.ink[600],
                    fontSize: '0.74rem',
                    lineHeight: 1.35,
                  }}
                >
                  {category.description}
                </Typography>

                {checked && (
                  <Box
                    aria-hidden="true"
                    sx={{
                      position: 'absolute',
                      top: 10,
                      right: 10,
                      display: 'grid',
                      placeItems: 'center',
                      width: 22,
                      height: 22,
                      borderRadius: '50%',
                      color: 'var(--text-inverse)',
                      backgroundColor: themeTokens.color.brand.rose,
                    }}
                  >
                    <Check size={15} strokeWidth={1.75} />
                  </Box>
                )}
              </Box>
            </ChoiceCard>
          );
        })}
      </Box>

      {errors.category && (
        <Typography
          role="alert"
          sx={{
            mt: 1.5,
            color: themeTokens.color.semantic.error,
            fontSize: '0.84rem',
            fontWeight: 600,
          }}
        >
          {errors.category}
        </Typography>
      )}
    </Box>
  );
}

export function DetailsStep({ form, errors, onChange }: StepProps) {
  const toggleNeed = (need: SpecialNeed) =>
    onChange({
      needs: form.needs.includes(need)
        ? form.needs.filter((item) => item !== need)
        : [...form.needs, need],
    });

  return (
    <Box sx={{ display: 'grid', gap: 3 }}>
      <Box component="fieldset" sx={fieldsetReset}>
        <Typography component="legend" sx={legendSx}>
          How urgent is it?
        </Typography>

        <Box
          sx={{
            display: 'grid',
            gridTemplateColumns:
              'repeat(auto-fit, minmax(min(100%, 180px), 1fr))',
            gap: 1.25,
          }}
        >
          {(Object.keys(urgencyMeta) as RequestUrgency[]).map((urgency) => (
            <ChoiceCard
              key={urgency}
              type="radio"
              name="urgency"
              value={urgency}
              checked={form.urgency === urgency}
              onChange={() => onChange({ urgency })}
            >
              <Box sx={{ px: 1.75, py: 1.4 }}>
                <Typography
                  sx={{
                    color: themeTokens.color.ink[950],
                    fontSize: '0.9rem',
                    fontWeight: 700,
                  }}
                >
                  {urgencyMeta[urgency].label}
                </Typography>
                <Typography
                  sx={{
                    color: themeTokens.color.ink[600],
                    fontSize: '0.76rem',
                  }}
                >
                  {urgencyMeta[urgency].description}
                </Typography>
              </Box>
            </ChoiceCard>
          ))}
        </Box>

        {form.urgency === 'emergency' && (
          <Box
            role="note"
            sx={{
              display: 'flex',
              gap: 1.25,
              mt: 1.5,
              p: 1.75,
              borderRadius: '14px',
              color: 'var(--tone-red-fg)',
              backgroundColor: 'var(--tone-red-bg)',
              border: '1px solid var(--danger-border)',
            }}
          >
            <CircleAlert size={18} strokeWidth={1.75} style={{ flexShrink: 0 }} />
            <Typography sx={{ fontSize: '0.86rem', lineHeight: 1.5 }}>
              <strong>If anyone is in immediate danger, contact your
              local emergency services first.</strong> Elysium is not an
              emergency line. You can still submit this request so
              responders know what is happening.
            </Typography>
          </Box>
        )}
      </Box>

      <TextField
        label="Tell us what is happening"
        value={form.description}
        onChange={(event) => onChange({ description: event.target.value })}
        multiline
        minRows={4}
        required
        error={Boolean(errors.description)}
        helperText={
          errors.description ??
          'Describe your situation and what you need. Avoid sharing bank or ID numbers.'
        }
        slotProps={{ htmlInput: { maxLength: 600 } }}
      />

      <Box
        sx={{
          display: 'grid',
          gridTemplateColumns: {
            xs: '1fr',
            sm: 'repeat(2, minmax(0, 1fr))',
          },
          gap: 2,
        }}
      >
        <TextField
          select
          label="District"
          value={form.district}
          onChange={(event) => onChange({ district: event.target.value })}
          required
          error={Boolean(errors.district)}
          helperText={errors.district}
          slotProps={{
            select: { native: true },
            inputLabel: { shrink: true },
          }}
        >
          <option value="">Choose a district</option>
          {districts.map((district) => (
            <option key={district} value={district}>
              {district}
            </option>
          ))}
        </TextField>

        <TextField
          label="Number of people"
          value={form.people}
          onChange={(event) => onChange({ people: event.target.value })}
          required
          error={Boolean(errors.people)}
          helperText={errors.people ?? 'Including yourself.'}
          slotProps={{
            htmlInput: { inputMode: 'numeric', maxLength: 3 },
          }}
        />

        <TextField
          label="Nearest landmark or address (optional)"
          value={form.locationNote}
          onChange={(event) => onChange({ locationNote: event.target.value })}
          error={Boolean(errors.locationNote)}
          helperText={
            errors.locationNote ?? 'Helps responders find you faster.'
          }
        />

        <TextField
          label="Phone number"
          type="tel"
          autoComplete="tel"
          value={form.phone}
          onChange={(event) => onChange({ phone: event.target.value })}
          required
          error={Boolean(errors.phone)}
          helperText={
            errors.phone ?? 'Only shared with verified responders.'
          }
        />

        <Box>
          <Typography
            component="label"
            htmlFor="request-attachments"
            sx={{
              display: 'block',
              mb: 0.75,
              color: themeTokens.color.ink[800],
              fontSize: '0.85rem',
              fontWeight: 650,
            }}
          >
            Photos (optional)
          </Typography>
          <Button
            component="label"
            variant="outlined"
            sx={{ textTransform: 'none' }}
          >
            Choose images
            <input
              id="request-attachments"
              hidden
              type="file"
              accept="image/*"
              multiple
              onChange={(event) => {
                const files = Array.from(event.target.files ?? []);
                onChange({
                  attachmentNames: files.map((file) => file.name),
                });
              }}
            />
          </Button>
          <Typography
            sx={{
              mt: 0.75,
              color: themeTokens.color.ink[600],
              fontSize: '0.78rem',
            }}
          >
            {form.attachmentNames.length
              ? `Attached: ${form.attachmentNames.join(', ')} (names only — uploads are not connected yet)`
              : 'File names are stored locally only. Uploads are not connected yet.'}
          </Typography>
        </Box>
      </Box>

      <Box component="fieldset" sx={fieldsetReset}>
        <Typography component="legend" sx={legendSx}>
          Is anyone with you who needs extra care?
        </Typography>

        <Box sx={{ display: 'flex', flexWrap: 'wrap', gap: 1 }}>
          {(Object.keys(needLabels) as SpecialNeed[]).map((need) => (
            <ChoiceCard
              key={need}
              type="checkbox"
              name="needs"
              value={need}
              checked={form.needs.includes(need)}
              onChange={() => toggleNeed(need)}
            >
              <Box
                sx={{
                  px: 1.75,
                  py: 0.9,
                  fontSize: '0.82rem',
                  fontWeight: 650,
                  color: themeTokens.color.ink[800],
                }}
              >
                {needLabels[need]}
              </Box>
            </ChoiceCard>
          ))}
        </Box>
      </Box>
    </Box>
  );
}

interface ReviewStepProps {
  form: RequestForm;
  consentError?: string;
  onChange: (patch: Partial<RequestForm>) => void;
  onEdit: (step: number) => void;
}

export function ReviewStep({
  form,
  consentError,
  onChange,
  onEdit,
}: ReviewStepProps) {
  const categories = form.categories.map((id) => helpCategoryById[id].label);

  const rows: Array<{ label: string; value: string; step: number }> = [
    {
      label: 'Types of help',
      value: categories.length ? categories.join(', ') : '',
      step: 0,
    },
    {
      label: 'Urgency',
      value: urgencyMeta[form.urgency].label,
      step: 1,
    },
    { label: 'What is happening', value: form.description, step: 1 },
    {
      label: 'Location',
      value: `${form.district} District${
        form.locationNote ? `, ${form.locationNote}` : ''
      }`,
      step: 1,
    },
    { label: 'People', value: form.people, step: 1 },
    {
      label: 'Extra care',
      value: form.needs.length
        ? form.needs.map((need) => needLabels[need]).join(', ')
        : 'None listed',
      step: 1,
    },
    { label: 'Phone', value: form.phone, step: 1 },
  ];

  return (
    <Box>
      <Typography
        component="h2"
        sx={{ ...legendSx, display: 'block' }}
      >
        Check your request
      </Typography>

      <Box
        component="dl"
        sx={{
          m: 0,
          overflow: 'hidden',
          borderRadius: '16px',
          border: `1px solid ${themeTokens.color.line.subtle}`,
        }}
      >
        {rows.map((row) => (
          <Box
            key={row.label}
            sx={{
              display: 'grid',
              gridTemplateColumns: {
                xs: '1fr auto',
                sm: '170px 1fr auto',
              },
              gap: 1.5,
              alignItems: 'start',
              px: 2,
              py: 1.4,
              backgroundColor: 'var(--panel-bg)',

              '&:not(:last-of-type)': {
                borderBottom: `1px solid ${themeTokens.color.line.subtle}`,
              },
            }}
          >
            <Typography
              component="dt"
              sx={{
                gridColumn: { xs: '1 / -1', sm: 'auto' },
                color: themeTokens.color.ink[600],
                fontSize: '0.78rem',
                fontWeight: 650,
              }}
            >
              {row.label}
            </Typography>

            <Typography
              component="dd"
              sx={{
                m: 0,
                color: themeTokens.color.ink[950],
                fontSize: '0.88rem',
                fontWeight: 600,
                overflowWrap: 'anywhere',
              }}
            >
              {row.value}
            </Typography>

            <Button
              type="button"
              size="small"
              onClick={() => onEdit(row.step)}
              aria-label={`Edit ${row.label}`}
              sx={{ minHeight: 30, color: themeTokens.color.focus }}
            >
              Edit
            </Button>
          </Box>
        ))}
      </Box>

      <FormControlLabel
        sx={{ alignItems: 'flex-start', mt: 2, mr: 0 }}
        control={
          <Checkbox
            checked={form.consent}
            onChange={(event) =>
              onChange({ consent: event.target.checked })
            }
            sx={{ mt: -0.5 }}
          />
        }
        label={
          <Typography sx={{ fontSize: '0.86rem', lineHeight: 1.5 }}>
            I agree that Elysium may share these details with verified
            responders so they can help me.
          </Typography>
        }
      />

      {consentError && (
        <Typography
          role="alert"
          sx={{
            ml: 4,
            color: themeTokens.color.semantic.error,
            fontSize: '0.82rem',
            fontWeight: 600,
          }}
        >
          {consentError}
        </Typography>
      )}

      <Box
        sx={{
          display: 'flex',
          gap: 1,
          mt: 1.5,
          color: themeTokens.color.ink[600],
        }}
      >
        <Info size={18} strokeWidth={1.75} style={{ marginTop: 2 }} />
        <Typography sx={{ fontSize: '0.78rem', lineHeight: 1.5 }}>
          You can cancel a request at any time from My Requests.
        </Typography>
      </Box>
    </Box>
  );
}
