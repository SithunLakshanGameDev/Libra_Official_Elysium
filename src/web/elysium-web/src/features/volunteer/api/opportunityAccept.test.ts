import { describe, expect, it } from 'vitest';

import { getOpportunityAcceptDisabledReason } from './opportunityAccept';
import type { OpportunitySummaryDto } from './volunteerApi';

const baseOpportunity = (
  overrides: Partial<OpportunitySummaryDto> = {},
): OpportunitySummaryDto => ({
  id: '11111111-1111-1111-1111-111111111111',
  title: 'Meal prep',
  category: 'Logistics',
  priority: 'Normal',
  capacity: 5,
  heldCount: 1,
  availableSeats: 4,
  startUtc: new Date(Date.now() + 86_400_000).toISOString(),
  endUtc: new Date(Date.now() + 172_800_000).toISOString(),
  publishStatus: 'Published',
  locationName: 'Kandy',
  shelterId: null,
  requiredSkillId: null,
  ...overrides,
});

describe('getOpportunityAcceptDisabledReason', () => {
  it('blocks unverified volunteers', () => {
    expect(
      getOpportunityAcceptDisabledReason(baseOpportunity(), 'Pending'),
    ).toMatch(/verified/i);
  });

  it('blocks unpublished opportunities', () => {
    expect(
      getOpportunityAcceptDisabledReason(
        baseOpportunity({ publishStatus: 'Draft' }),
        'Verified',
      ),
    ).toMatch(/not open/i);
  });

  it('blocks when already started', () => {
    expect(
      getOpportunityAcceptDisabledReason(
        baseOpportunity({
          startUtc: new Date(Date.now() - 1000).toISOString(),
        }),
        'Verified',
      ),
    ).toMatch(/started/i);
  });

  it('blocks when at capacity', () => {
    expect(
      getOpportunityAcceptDisabledReason(
        baseOpportunity({ availableSeats: 0, heldCount: 5 }),
        'Verified',
      ),
    ).toMatch(/seats/i);
  });

  it('allows verified volunteers on open shifts', () => {
    expect(
      getOpportunityAcceptDisabledReason(baseOpportunity(), 'Verified'),
    ).toBeNull();
  });
});