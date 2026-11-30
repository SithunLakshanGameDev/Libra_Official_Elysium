import type { OpportunitySummaryDto } from './volunteerApi';

export function getOpportunityAcceptDisabledReason(
  opportunity: OpportunitySummaryDto,
  verificationStatus: string | null | undefined,
  now: Date = new Date(),
): string | null {
  if (!verificationStatus || verificationStatus !== 'Verified') {
    return 'Only verified volunteers can accept opportunities.';
  }
  if (opportunity.publishStatus !== 'Published') {
    return 'This opportunity is not open for volunteers.';
  }
  if (new Date(opportunity.startUtc) <= now) {
    return 'This opportunity has already started.';
  }
  if (opportunity.availableSeats <= 0) {
    return 'No seats remaining.';
  }
  return null;
}