import type { HelpCategoryId } from '../shared/categories';

/** Backend AssistanceRequestStatus values (string keys used in the local store). */
export type RequestStatus =
  | 'Submitted'
  | 'UnderReview'
  | 'AwaitingHumanDecision'
  | 'Approved'
  | 'Rejected'
  | 'Assigned'
  | 'InProgress'
  | 'Fulfilled'
  | 'Closed'
  | 'Cancelled';

export type RequestUrgency = 'routine' | 'urgent' | 'emergency';

export type SpecialNeed =
  | 'children'
  | 'elderly'
  | 'disability'
  | 'pregnant'
  | 'pets';

export interface TimelineEntry {
  label: string;
  detail: string;
  whenLabel: string;
}

/** Why a request needs the citizen to do something. The wording comes with the reason. */
export type AttentionReason =
  | 'information_required'
  | 'contact_attempted'
  | 'allocation_expiring'
  | 'acknowledgment_required'
  | 'conflict';

export interface RequestAttention {
  reason: AttentionReason;
  message: string;
}

export interface AiRecommendation {
  providerName: string;
  providerVersion: string;
  recommendedPriority: 'Low' | 'Medium' | 'High' | 'Critical';
  confidence: number;
  confidenceLabel: 'Low coverage' | 'Partial coverage' | 'High coverage';
  explanation: string;
  factors: string[];
  generatedLabel: string;
  status: 'pending_review' | 'reviewed' | 'unavailable' | 'failed';
}

export interface HumanDecision {
  finalPriority: 'Low' | 'Medium' | 'High' | 'Critical';
  decision: 'Approved' | 'Modified' | 'Rejected' | 'Deferred';
  reviewerLabel: string;
  reviewedLabel: string;
  overrideReason?: string;
}

export interface AssistanceRequest {
  id: string;
  category: HelpCategoryId;
  categories?: HelpCategoryId[];
  title: string;
  district: string;
  locationNote: string;
  description: string;
  urgency: RequestUrgency;
  people: number;
  needs: SpecialNeed[];
  phone: string;
  status: RequestStatus;
  submittedLabel: string;
  nextStep: string;
  assignedCoordinator?: string;
  /** Present only while the citizen has something to do. */
  attention?: RequestAttention;
  aiRecommendation?: AiRecommendation;
  humanDecision?: HumanDecision;
  timeline: TimelineEntry[];
}

export const ongoingStatuses: RequestStatus[] = [
  'Submitted',
  'UnderReview',
  'AwaitingHumanDecision',
  'Approved',
  'Assigned',
  'InProgress',
];
