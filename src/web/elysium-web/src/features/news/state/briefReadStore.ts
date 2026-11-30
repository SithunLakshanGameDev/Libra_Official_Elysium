const STORAGE_KEY = 'elysium.situationBrief.readIds';

type Listener = () => void;

let readIds = loadReadIds();
const listeners = new Set<Listener>();

function loadReadIds(): Set<string> {
  if (typeof window === 'undefined') {
    return new Set();
  }

  try {
    const raw = window.localStorage.getItem(STORAGE_KEY);
    if (!raw) {
      return new Set();
    }

    const parsed = JSON.parse(raw) as unknown;
    if (!Array.isArray(parsed)) {
      return new Set();
    }

    return new Set(parsed.filter((id): id is string => typeof id === 'string'));
  } catch {
    return new Set();
  }
}

function persist() {
  if (typeof window === 'undefined') {
    return;
  }

  window.localStorage.setItem(STORAGE_KEY, JSON.stringify([...readIds]));
}

function notify() {
  listeners.forEach((listener) => listener());
}

export function isBriefArticleRead(id: string): boolean {
  return readIds.has(id);
}

export function markBriefArticleRead(id: string) {
  if (readIds.has(id)) {
    return;
  }

  readIds = new Set(readIds);
  readIds.add(id);
  persist();
  notify();
}

export function getBriefReadSnapshot(): Set<string> {
  return readIds;
}

export function subscribeBriefRead(listener: Listener) {
  listeners.add(listener);
  return () => {
    listeners.delete(listener);
  };
}

/** Test helper — clears in-memory + storage state. */
export function resetBriefReadStore() {
  readIds = new Set();
  if (typeof window !== 'undefined') {
    window.localStorage.removeItem(STORAGE_KEY);
  }
  notify();
}
