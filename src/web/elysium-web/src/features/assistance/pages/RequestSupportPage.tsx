import { useEffect, useRef, useState } from 'react';

import { ArrowLeft, ArrowRight, Check, ListChecks } from 'lucide-react';
import { Alert, Box, Button, CircularProgress, Typography } from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import {
  PageCard,
  RailTitle,
} from '../../../components/page/PageCard';
import { PageHeader } from '../../../components/layout/PageHeader';
import { PageLayout } from '../../../components/layout/PageLayout';
import { useAccount } from '../../../hooks/useAccount';
import { assistanceDetailsPath, routePaths } from '../../../routes/routePaths';
import { roseButtonSx, softButtonSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import { useSignInDialog } from '../../identity/context/SignInDialogContext';
import { helpCategoryById } from '../../shared/categories';
import {
  DetailsStep,
  NeedStep,
  ReviewStep,
  emptyForm,
} from '../components/requestSteps';
import type { RequestForm } from '../components/requestSteps';
import { validateDetails } from '../schemas';
import {
  clearRequestDraft,
  loadRequestDraft,
  saveRequestDraft,
} from '../state/requestDraft';
import { addRequest, createRequestId } from '../state/requestsStore';

const stepLabels = ['Your need', 'Details', 'Review', 'Confirmation'] as const;

export function RequestSupportPage() {
  const draft = loadRequestDraft();
  const [step, setStep] = useState(draft?.step ?? 0);
  const [form, setForm] = useState<RequestForm>(draft?.form ?? emptyForm);
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [submitting, setSubmitting] = useState(false);
  const [referenceId, setReferenceId] = useState('');
  const headingRef = useRef<HTMLHeadingElement>(null);
  const { isSignedIn } = useAccount();
  const { openSignIn } = useSignInDialog();

  // Move focus to the step heading whenever the step changes, so keyboard and
  // screen-reader users land at the top of the new content.
  useEffect(() => {
    headingRef.current?.focus();
  }, [step]);

  useEffect(() => {
    if (step >= 3) return;
    saveRequestDraft({
      form,
      step,
      attachmentNames: form.attachmentNames,
    });
  }, [form, step]);

  const update = (patch: Partial<RequestForm>) => {
    setForm((current) => ({ ...current, ...patch }));

    const cleared = Object.keys(patch);
    setErrors((current) => {
      const next = { ...current };
      cleared.forEach((key) => delete next[key]);
      return next;
    });
  };

  const goNext = () => {
    if (step === 0) {
      if (form.categories.length === 0) {
        setErrors({ category: 'Choose the type of help you need to continue.' });
        return;
      }
    }

    if (step === 1) {
      const found = validateDetails({
        description: form.description,
        people: form.people,
        district: form.district,
        locationNote: form.locationNote,
        phone: form.phone,
      });

      if (Object.keys(found).length > 0) {
        setErrors(found);
        return;
      }
    }

    setErrors({});
    setStep((current) => current + 1);
  };

  const submit = async () => {
    if (!form.consent) {
      setErrors({
        consent: 'Please confirm so we can share your request with responders.',
      });
      return;
    }

    if (form.categories.length === 0) return;

    if (!isSignedIn) {
      saveRequestDraft({ form, step: 2, attachmentNames: form.attachmentNames });
      openSignIn({
        onSuccess: () => {
          setStep(2);
        },
      });
      return;
    }

    setSubmitting(true);

    // Local store only — Assistance API is not JWT-connected yet.
    await new Promise((resolve) => setTimeout(resolve, 700));

    const id = createRequestId();
    const primaryCategory = form.categories[0];
    const category = helpCategoryById[primaryCategory];

    addRequest({
      id,
      category: primaryCategory,
      categories: form.categories,
      title: category.label,
      district: form.district,
      locationNote: form.locationNote.trim(),
      description: form.description.trim(),
      urgency: form.urgency,
      people: Number(form.people),
      needs: form.needs,
      phone: form.phone.trim(),
      status: 'Submitted',
      submittedLabel: 'Just now',
      nextStep:
        'A coordinator will review your request and contact you on the number you gave.',
      timeline: [
        {
          label: 'Request submitted',
          detail: 'Your request was received (local store — Assistance service not yet connected).',
          whenLabel: 'Just now',
        },
      ],
    });

    clearRequestDraft();
    setReferenceId(id);
    setSubmitting(false);
    setStep(3);
  };

  const done = step === stepLabels.length - 1;

  return (
    <PageLayout
      rail={
        done ? undefined : (
          <>
            <PageCard>
              <RailTitle id="next-title">What happens next</RailTitle>

              <Box
                component="ol"
                aria-labelledby="next-title"
                sx={{
                  display: 'grid',
                  gap: 1.5,
                  m: 0,
                  mt: 1.5,
                  p: 0,
                  listStyle: 'none',
                }}
              >
                {[
                  'A coordinator reviews your request.',
                  'Resources are matched to your location.',
                  'You are contacted and can follow progress in My Requests.',
                ].map((text, index) => (
                  <Box
                    component="li"
                    key={text}
                    sx={{ display: 'flex', gap: 1.25 }}
                  >
                    <Box
                      aria-hidden="true"
                      sx={{
                        display: 'grid',
                        flexShrink: 0,
                        placeItems: 'center',
                        width: 24,
                        height: 24,
                        borderRadius: '50%',
                        color: themeTokens.color.brand.lavender,
                        backgroundColor: themeTokens.color.brand.lavenderSoft,
                        fontSize: '0.75rem',
                        fontWeight: 700,
                      }}
                    >
                      {index + 1}
                    </Box>
                    <Typography
                      sx={{
                        color: themeTokens.color.ink[700],
                        fontSize: '0.84rem',
                        lineHeight: 1.45,
                      }}
                    >
                      {text}
                    </Typography>
                  </Box>
                ))}
              </Box>
            </PageCard>
          </>
        )
      }
    >
      <PageCard labelledBy="request-support-title">
        <PageHeader
          id="request-support-title"
          title="Request Support"
          subtitle="Tell us what you need. We'll help you find the right support."
        />

        {!done && (
          <Alert severity="info" sx={{ mt: 2 }}>
            Assistance service not yet connected — drafts stay in this browser
            (session storage) and submitted requests are stored locally for the
            demo.
          </Alert>
        )}

        {!done && (
          <Box
            component="section"
            aria-labelledby="danger-title"
            sx={{
              mt: 2,
              p: 1.5,
              borderRadius: '14px',
              backgroundColor: 'var(--danger-bg)',
              border: '1px solid var(--danger-border)',
            }}
          >
            <Typography
              id="danger-title"
              component="h2"
              sx={{ color: themeTokens.color.ink[950], fontSize: '0.9rem', fontWeight: 750 }}
            >
              In immediate danger?
            </Typography>
            <Typography
              sx={{ mt: 0.5, color: themeTokens.color.ink[800], fontSize: '0.84rem', lineHeight: 1.5 }}
            >
              Contact your official local emergency services first. Elysium
              coordinates community support and is not an emergency line.
            </Typography>
          </Box>
        )}

        <Stepper current={step} />

        {done ? (
          <SuccessView referenceId={referenceId} headingRef={headingRef} />
        ) : (
          <Box sx={{ mt: 3 }}>
            <Typography
              component="h2"
              ref={headingRef}
              tabIndex={-1}
              sx={{
                mb: 2,
                color: themeTokens.color.ink[600],
                fontSize: '0.78rem',
                fontWeight: 700,
                letterSpacing: '0.06em',
                textTransform: 'uppercase',
                outline: 'none',
              }}
            >
              Step {step + 1} of {stepLabels.length}: {stepLabels[step]}
            </Typography>

            {step === 0 && (
              <NeedStep form={form} errors={errors} onChange={update} />
            )}

            {step === 1 && (
              <DetailsStep form={form} errors={errors} onChange={update} />
            )}

            {step === 2 && (
              <ReviewStep
                form={form}
                consentError={errors.consent}
                onChange={update}
                onEdit={setStep}
              />
            )}

            <Box
              sx={{
                display: 'flex',
                flexWrap: 'wrap',
                justifyContent: 'space-between',
                gap: 1.5,
                mt: 4,
                // Stays reachable on short screens instead of scrolling out of view.
                position: 'sticky',
                bottom: 0,
                zIndex: 2,
                py: 1.5,
                mx: -0.5,
                px: 0.5,
                backgroundColor: 'var(--panel-bg)',
                borderTop: `1px solid ${themeTokens.color.line.subtle}`,
              }}
            >
              {step > 0 ? (
                <Button
                  type="button"
                  variant="outlined"
                  startIcon={<ArrowLeft size={18} strokeWidth={1.75} />}
                  onClick={() => setStep((current) => current - 1)}
                  sx={softButtonSx}
                >
                  Back
                </Button>
              ) : (
                <span />
              )}

              {step < stepLabels.length - 2 ? (
                <Button
                  type="button"
                  variant="contained"
                  endIcon={<ArrowRight size={18} strokeWidth={1.75} />}
                  onClick={goNext}
                  sx={roseButtonSx}
                >
                  Next
                </Button>
              ) : (
                <Button
                  type="button"
                  variant="contained"
                  disabled={submitting}
                  onClick={submit}
                  startIcon={
                    submitting ? (
                      <CircularProgress size={16} color="inherit" aria-hidden="true" />
                    ) : undefined
                  }
                  sx={roseButtonSx}
                >
                  {submitting ? 'Submitting…' : 'Submit request'}
                </Button>
              )}
            </Box>
          </Box>
        )}
      </PageCard>
    </PageLayout>
  );
}

function Stepper({ current }: { current: number }) {
  return (
    <Box
      component="ol"
      aria-label="Progress"
      sx={{
        display: 'grid',
        gridTemplateColumns: 'repeat(4, minmax(0, 1fr))',
        m: 0,
        mt: 3,
        p: 0,
        listStyle: 'none',
      }}
    >
      {stepLabels.map((label, index) => {
        const complete = index < current;
        const active = index === current;

        return (
          <Box
            component="li"
            key={label}
            aria-current={active ? 'step' : undefined}
            sx={{
              position: 'relative',
              display: 'grid',
              justifyItems: 'center',
              gap: 0.75,

              // connector line to the previous step
              '&:not(:first-of-type)::before': {
                content: '""',
                position: 'absolute',
                top: 15,
                right: '50%',
                width: '100%',
                height: 2,
                backgroundColor:
                  index <= current ? 'var(--primary)' : 'var(--border-color)',
              },
            }}
          >
            <Box
              aria-hidden="true"
              sx={{
                position: 'relative',
                zIndex: 1,
                display: 'grid',
                placeItems: 'center',
                width: 32,
                height: 32,
                borderRadius: '50%',
                color:
                  complete || active
                    ? 'var(--text-inverse)'
                    : themeTokens.color.ink[600],
                backgroundColor:
                  complete || active ? 'var(--primary)' : 'var(--surface-secondary)',
                outline: active ? '3px solid var(--nav-active-border)' : 'none',
                outlineOffset: 2,
                boxShadow: 'none',
                fontSize: '0.82rem',
                fontWeight: 700,
              }}
            >
              {complete ? <Check size={18} strokeWidth={1.75} /> : index + 1}
            </Box>

            <Typography
              sx={{
                color: active
                  ? themeTokens.color.ink[950]
                  : themeTokens.color.ink[600],
                fontSize: '0.76rem',
                fontWeight: active ? 700 : 550,
                textAlign: 'center',
              }}
            >
              {label}
              <Box
                component="span"
                sx={visuallyHiddenSx}
              >
                {complete ? ' (completed)' : active ? ' (current step)' : ''}
              </Box>
            </Typography>
          </Box>
        );
      })}
    </Box>
  );
}

const visuallyHiddenSx = {
  position: 'absolute',
  width: 1,
  height: 1,
  margin: -1,
  overflow: 'hidden',
  clip: 'rect(0 0 0 0)',
  whiteSpace: 'nowrap',
} as const;

function SuccessView({
  referenceId,
  headingRef,
}: {
  referenceId: string;
  headingRef: React.RefObject<HTMLHeadingElement | null>;
}) {
  return (
    <Box
      sx={{
        display: 'grid',
        justifyItems: 'center',
        gap: 1.5,
        px: 2,
        py: 5,
        textAlign: 'center',
      }}
    >
      <Box
        aria-hidden="true"
        sx={{
          display: 'grid',
          placeItems: 'center',
          width: 72,
          height: 72,
          borderRadius: '50%',
          color: 'var(--success)',
          backgroundColor: 'var(--tone-teal-bg)',
        }}
      >
        <ListChecks size={40} strokeWidth={1.75} />
      </Box>

      <Typography
        component="h2"
        ref={headingRef}
        tabIndex={-1}
        sx={{
          color: themeTokens.color.ink[950],
          fontSize: '1.4rem',
          fontWeight: 750,
          outline: 'none',
        }}
      >
        Your request has been submitted
      </Typography>

      <Typography
        sx={{
          maxWidth: 440,
          color: themeTokens.color.ink[700],
          fontSize: '0.92rem',
          lineHeight: 1.55,
        }}
      >
        Thank you for letting us know. A coordinator will review it and
        contact you on the number you gave. Keep your phone nearby.
      </Typography>

      <Typography
        sx={{
          px: 2,
          py: 0.75,
          borderRadius: themeTokens.radius.pill,
          color: themeTokens.color.ink[900],
          backgroundColor: themeTokens.color.brand.lavenderSoft,
          fontSize: '0.86rem',
          fontWeight: 700,
        }}
      >
        Reference: {referenceId}
      </Typography>

      <Box
        sx={{
          display: 'flex',
          flexWrap: 'wrap',
          justifyContent: 'center',
          gap: 1.5,
          mt: 1,
        }}
      >
        <Button
          component={RouterLink}
          to={assistanceDetailsPath(referenceId)}
          variant="contained"
          sx={roseButtonSx}
        >
          Track this request
        </Button>

        <Button
          component={RouterLink}
          to={routePaths.assistance.root}
          variant="outlined"
          sx={softButtonSx}
        >
          View My Requests
        </Button>
      </Box>
    </Box>
  );
}
