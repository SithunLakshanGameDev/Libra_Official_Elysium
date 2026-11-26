import type { HelpCategoryId } from '../shared/categories';

export type RequestStatus =
  | 'in_review'
  | 'approved'
  | 'completed'
  | 'cancelled';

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

export interface AssistanceRequest {
  id: string;
  category: HelpCategoryId;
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
  /** Present only while the citizen has something to do. */
  attention?: RequestAttention;
  timeline: TimelineEntry[];
}

export const ongoingStatuses: RequestStatus[] = ['in_review', 'approved'];
