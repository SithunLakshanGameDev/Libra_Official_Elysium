import { useState } from 'react';

import { ArrowLeft, Check } from 'lucide-react';
import {
  Box,
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogContentText,
  DialogTitle,
  Typography,
} from '@mui/material';
import { Link as RouterLink, useParams } from 'react-router-dom';

import { AccentIcon } from '../../../components/page/Badges';
import { EmptyState } from '../../../components/page/EmptyState';
import {
  PageCard,
  RailTitle,
} from '../../../components/page/PageCard';
import { PageHeader } from '../../../components/layout/PageHeader';
import { PageLayout } from '../../../components/layout/PageLayout';
import { SampleDataNotice } from '../../../components/page/SampleDataNotice';
import { routePaths } from '../../../routes/routePaths';
import { softButtonSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import { helpCategoryById } from '../../shared/categories';
import { RequestStatusChip } from '../components/RequestStatusChip';
import { cancelRequest, useRequests } from '../state/requestsStore';
import { needLabels, statusMeta, urgencyMeta } from '../statusMeta';
import { ongoingStatuses } from '../types';

export function RequestDetailsPage() {
  const { requestId } = useParams<{ requestId: string }>();
  const requests = useRequests();
  const request = requests.find((item) => item.id === requestId);
  const [confirmOpen, setConfirmOpen] = useState(false);

  if (!request) {
    return (
      <PageCard>
        <EmptyState
          icon={<ArrowLeft size={18} strokeWidth={1.75} />}
          title="We could not find that request"
          message="It may have been removed, or the link may be incorrect."
          action={
            <Button
              component={RouterLink}
              to={routePaths.assistance.root}
              variant="outlined"
            >
              Back to My Requests
            </Button>
          }
        />
      </PageCard>
    );
  }

  const category = helpCategoryById[request.category];
  const canCancel = ongoingStatuses.includes(request.status);

  const details: Array<[string, string]> = [
    ['Reference', request.id],
    ['Type of help', category.label],
    ['Urgency', urgencyMeta[request.urgency].label],
    [
      'Location',
      `${request.district} District${
        request.locationNote ? `, ${request.locationNote}` : ''
      }`,
    ],
    ['People affected', String(request.people)],
    [
      'Also with you',
      request.needs.length
        ? request.needs.map((need) => needLabels[need]).join(', ')
        : 'None listed',
    ],
    ['Contact number', request.phone],
    ['Submitted', request.submittedLabel],
    [
      'Assigned coordinator',
      request.assignedCoordinator ?? 'Not assigned yet',
    ],
  ];

  const recommendation = request.aiRecommendation;
  const humanDecision = request.humanDecision;

  return (
    <PageLayout
      rail={
        <>
          <PageCard>
            <RailTitle id="next-step-title">What happens next</RailTitle>

            <Typography
              sx={{
                mt: 0.75,
                color: themeTokens.color.ink[700],
                fontSize: '0.86rem',
                lineHeight: 1.55,
              }}
            >
              {request.nextStep}
            </Typography>

            {canCancel && (
              <Button
                type="button"
                variant="outlined"
                onClick={() => setConfirmOpen(true)}
                sx={{ ...softButtonSx, mt: 2 }}
              >
                Cancel this request
              </Button>
            )}
          </PageCard>
        </>
      }
    >
      <PageCard labelledBy="request-title">
        <Button
          component={RouterLink}
          to={routePaths.assistance.root}
          startIcon={<ArrowLeft size={18} strokeWidth={1.75} />}
          sx={{ mb: 1.5, ml: -1, color: themeTokens.color.focus }}
        >
          My Requests
        </Button>

        <Box
          sx={{
            display: 'flex',
            alignItems: 'center',
            gap: 1.75,
          }}
        >
          <AccentIcon tone={category.tone} size={52}>
            {category.icon}
          </AccentIcon>

          <Box sx={{ minWidth: 0 }}>
            <Typography
              sx={{
                color: themeTokens.color.ink[600],
                fontSize: '0.74rem',
                fontWeight: 650,
                letterSpacing: '0.03em',
              }}
            >
              {request.id}
            </Typography>

            <PageHeader id="request-title" title={request.title} />
          </Box>

          <Box sx={{ ml: 'auto' }}>
            <RequestStatusChip status={request.status} />
          </Box>
        </Box>

        <Box sx={{ mt: 2 }}>
          <SampleDataNotice
            title="Assistance service not yet connected"
            children={`This request is stored in the browser local demo store. Status shown as ${statusMeta[request.status].label}. Live Assistance tracking requires JWT auth and a CrisisId on the API.`}
          />
        </Box>

        <Typography
          sx={{
            mt: 2.5,
            color: themeTokens.color.ink[800],
            fontSize: '0.92rem',
            lineHeight: 1.6,
          }}
        >
          {request.description}
        </Typography>

        <Box
          sx={{
            display: 'grid',
            gap: 1.5,
            mt: 2.5,
          }}
        >
          <Box
            sx={{
              p: 1.75,
              borderRadius: '14px',
              backgroundColor: 'var(--panel-bg)',
              border: `1px solid ${themeTokens.color.line.subtle}`,
            }}
          >
            <Typography
              component="h2"
              sx={{
                color: themeTokens.color.ink[950],
                fontSize: '0.95rem',
                fontWeight: 750,
              }}
            >
              AI recommendation
            </Typography>
            {!recommendation || recommendation.status === 'unavailable' ? (
              <Typography sx={{ mt: 0.75, color: themeTokens.color.ink[600], fontSize: '0.84rem' }}>
                Recommendation is unavailable. A coordinator will review this request manually.
              </Typography>
            ) : recommendation.status === 'failed' ? (
              <Typography sx={{ mt: 0.75, color: themeTokens.color.semantic.error, fontSize: '0.84rem' }}>
                Recommendation provider failed. Manual review is required.
              </Typography>
            ) : (
              <Box sx={{ mt: 1, display: 'grid', gap: 0.75 }}>
                <Typography sx={{ color: themeTokens.color.ink[900], fontSize: '0.86rem', fontWeight: 700 }}>
                  Suggested priority: {recommendation.recommendedPriority}
                </Typography>
                <Typography sx={{ color: themeTokens.color.ink[700], fontSize: '0.82rem' }}>
                  Confidence ({recommendation.confidenceLabel}): {(recommendation.confidence * 100).toFixed(0)}%
                </Typography>
                <Typography sx={{ color: themeTokens.color.ink[700], fontSize: '0.82rem', lineHeight: 1.45 }}>
                  {recommendation.explanation}
                </Typography>
                {recommendation.factors.length > 0 && (
                  <Box component="ul" sx={{ m: 0, pl: 2, color: themeTokens.color.ink[700], fontSize: '0.8rem' }}>
                    {recommendation.factors.map((factor) => (
                      <li key={factor}>{factor}</li>
                    ))}
                  </Box>
                )}
                <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.76rem' }}>
                  Provider: {recommendation.providerName} v{recommendation.providerVersion} · Generated {recommendation.generatedLabel}
                </Typography>
              </Box>
            )}
          </Box>

          <Box
            sx={{
              p: 1.75,
              borderRadius: '14px',
              backgroundColor: 'var(--panel-bg)',
              border: `1px solid ${themeTokens.color.line.subtle}`,
            }}
          >
            <Typography
              component="h2"
              sx={{
                color: themeTokens.color.ink[950],
                fontSize: '0.95rem',
                fontWeight: 750,
              }}
            >
              Human decision
            </Typography>
            {!recommendation || recommendation.status === 'pending_review' ? (
              <Typography sx={{ mt: 0.75, color: themeTokens.color.ink[600], fontSize: '0.84rem' }}>
                Pending human review. Final prioritization is not set yet.
              </Typography>
            ) : humanDecision ? (
              <Box sx={{ mt: 1, display: 'grid', gap: 0.75 }}>
                <Typography sx={{ color: themeTokens.color.ink[900], fontSize: '0.86rem', fontWeight: 700 }}>
                  Final priority: {humanDecision.finalPriority}
                </Typography>
                <Typography sx={{ color: themeTokens.color.ink[700], fontSize: '0.82rem' }}>
                  Decision: {humanDecision.decision}
                </Typography>
                <Typography sx={{ color: themeTokens.color.ink[700], fontSize: '0.82rem' }}>
                  Reviewer: {humanDecision.reviewerLabel} · {humanDecision.reviewedLabel}
                </Typography>
                {humanDecision.overrideReason && (
                  <Typography sx={{ color: themeTokens.color.ink[700], fontSize: '0.82rem', lineHeight: 1.45 }}>
                    Override reason: {humanDecision.overrideReason}
                  </Typography>
                )}
              </Box>
            ) : (
              <Typography sx={{ mt: 0.75, color: themeTokens.color.ink[600], fontSize: '0.84rem' }}>
                No human decision record is available yet.
              </Typography>
            )}
          </Box>
        </Box>

        <Box
          component="dl"
          sx={{
            display: 'grid',
            gridTemplateColumns: {
              xs: '1fr',
              sm: 'repeat(2, minmax(0, 1fr))',
            },
            gap: 1.5,
            m: 0,
            mt: 2.5,
          }}
        >
          {details.map(([label, value]) => (
            <Box
              key={label}
              sx={{
                p: 1.5,
                borderRadius: '14px',
                backgroundColor: 'var(--panel-bg)',
                border: `1px solid ${themeTokens.color.line.subtle}`,
              }}
            >
              <Typography
                component="dt"
                sx={{
                  color: themeTokens.color.ink[600],
                  fontSize: '0.72rem',
                  fontWeight: 650,
                }}
              >
                {label}
              </Typography>

              <Typography
                component="dd"
                sx={{
                  m: 0,
                  mt: 0.25,
                  color: themeTokens.color.ink[950],
                  fontSize: '0.9rem',
                  fontWeight: 600,
                }}
              >
                {value}
              </Typography>
            </Box>
          ))}
        </Box>

        <Typography
          component="h2"
          sx={{
            mt: 3.5,
            mb: 1.5,
            color: themeTokens.color.ink[950],
            fontSize: '1.1rem',
            fontWeight: 750,
          }}
        >
          Progress
        </Typography>

        <Box
          component="ol"
          aria-label="Request progress"
          sx={{ m: 0, p: 0, listStyle: 'none' }}
        >
          {request.timeline.map((entry, index) => {
            const isLast = index === request.timeline.length - 1;

            return (
              <Box
                component="li"
                key={`${entry.label}-${index}`}
                aria-current={isLast ? 'step' : undefined}
                sx={{
                  position: 'relative',
                  display: 'grid',
                  gridTemplateColumns: '32px minmax(0, 1fr)',
                  columnGap: 1.5,
                  pb: isLast ? 0 : 2.25,

                  '&:not(:last-of-type)::before': {
                    content: '""',
                    position: 'absolute',
                    left: 15,
                    top: 30,
                    bottom: 2,
                    width: 2,
                    backgroundColor: 'var(--border-color)',
                  },
                }}
              >
                <Box
                  aria-hidden="true"
                  sx={{
                    display: 'grid',
                    placeItems: 'center',
                    width: 30,
                    height: 30,
                    borderRadius: '50%',
                    color: 'var(--text-inverse)',
                    backgroundColor: isLast
                      ? themeTokens.color.brand.rose
                      : themeTokens.color.brand.lavender,
                  }}
                >
                  <Check size={18} strokeWidth={1.75} />
                </Box>

                <Box>
                  <Typography
                    sx={{
                      color: themeTokens.color.ink[950],
                      fontSize: '0.9rem',
                      fontWeight: 700,
                    }}
                  >
                    {entry.label}
                  </Typography>
                  <Typography
                    sx={{
                      color: themeTokens.color.ink[600],
                      fontSize: '0.8rem',
                    }}
                  >
                    {entry.detail} &middot; {entry.whenLabel}
                  </Typography>
                </Box>
              </Box>
            );
          })}
        </Box>
      </PageCard>

      <Dialog
        open={confirmOpen}
        onClose={() => setConfirmOpen(false)}
        aria-labelledby="cancel-request-title"
      >
        <DialogTitle id="cancel-request-title">
          Cancel this request?
        </DialogTitle>

        <DialogContent>
          <DialogContentText>
            Responders will stop working on {request.id}. You can
            always submit a new request later.
          </DialogContentText>
        </DialogContent>

        <DialogActions sx={{ px: 3, pb: 2 }}>
          <Button onClick={() => setConfirmOpen(false)}>
            Keep request
          </Button>

          <Button
            variant="contained"
            color="error"
            onClick={() => {
              cancelRequest(request.id);
              setConfirmOpen(false);
            }}
          >
            Cancel request
          </Button>
        </DialogActions>
      </Dialog>
    </PageLayout>
  );
}
