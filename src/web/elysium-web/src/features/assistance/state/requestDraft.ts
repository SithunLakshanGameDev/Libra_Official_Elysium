import { emptyForm, type RequestForm } from '../components/requestSteps';

const DRAFT_KEY = 'elysium.requestDraft';

export interface RequestDraft {
  form: RequestForm;
  step: number;
  attachmentNames: string[];
}

export function loadRequestDraft(): RequestDraft | null {
  try {
    const raw = sessionStorage.getItem(DRAFT_KEY);
    if (!raw) return null;
    const parsed = JSON.parse(raw) as RequestDraft;
    if (!parsed?.form || typeof parsed.step !== 'number') return null;
    return {
      form: { ...emptyForm, ...parsed.form },
      step: parsed.step,
      attachmentNames: parsed.attachmentNames ?? [],
    };
  } catch {
    return null;
  }
}

export function saveRequestDraft(draft: RequestDraft) {
  try {
    sessionStorage.setItem(DRAFT_KEY, JSON.stringify(draft));
  } catch {
    // Ignore quota / private mode failures.
  }
}

export function clearRequestDraft() {
  try {
    sessionStorage.removeItem(DRAFT_KEY);
  } catch {
    // Ignore.
  }
}
