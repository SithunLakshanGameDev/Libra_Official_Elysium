import { useSyncExternalStore } from 'react';

import { newsArticles } from '../data/newsArticles';

const storageKey = 'elysium-news-unread-state-v1';

interface UnreadState {
  seenNewsIds: string[];
  seenAlertIds: string[];
}

interface UnreadSnapshot {
  hasUnreadNews: boolean;
  hasUnreadAlerts: boolean;
}

const allNewsIds = newsArticles.map((article) => article.id);
const alertNewsIds = newsArticles
  .filter((article) => article.category === 'alert')
  .map((article) => article.id);

const listeners = new Set<() => void>();

function loadState(): UnreadState {
  if (typeof window === 'undefined') {
    return { seenNewsIds: [], seenAlertIds: [] };
  }

  try {
    const raw = window.localStorage.getItem(storageKey);
    if (!raw) return { seenNewsIds: [], seenAlertIds: [] };

    const parsed = JSON.parse(raw) as Partial<UnreadState>;
    return {
      seenNewsIds: Array.isArray(parsed.seenNewsIds) ? parsed.seenNewsIds : [],
      seenAlertIds: Array.isArray(parsed.seenAlertIds) ? parsed.seenAlertIds : [],
    };
  } catch {
    return { seenNewsIds: [], seenAlertIds: [] };
  }
}

let state = loadState();
let snapshotCache: UnreadSnapshot = {
  hasUnreadNews: true,
  hasUnreadAlerts: true,
};

function saveState() {
  if (typeof window === 'undefined') return;
  window.localStorage.setItem(storageKey, JSON.stringify(state));
}

function emit() {
  listeners.forEach((listener) => listener());
}

function setState(next: UnreadState) {
  state = next;
  saveState();
  emit();
}

function subscribe(listener: () => void) {
  listeners.add(listener);
  return () => listeners.delete(listener);
}

function getSnapshot(): UnreadSnapshot {
  if (typeof window !== 'undefined') {
    state = loadState();
  }

  const hasUnreadNews = allNewsIds.some((id) => !state.seenNewsIds.includes(id));
  const hasUnreadAlerts = alertNewsIds.some((id) => !state.seenAlertIds.includes(id));

  if (
    snapshotCache.hasUnreadNews === hasUnreadNews &&
    snapshotCache.hasUnreadAlerts === hasUnreadAlerts
  ) {
    return snapshotCache;
  }

  snapshotCache = { hasUnreadNews, hasUnreadAlerts };
  return snapshotCache;
}

export function markNewsAsSeen(ids = allNewsIds) {
  const merged = new Set([...state.seenNewsIds, ...ids]);
  if (merged.size === state.seenNewsIds.length) return;
  setState({ ...state, seenNewsIds: Array.from(merged) });
}

export function markAlertsAsSeen(ids = alertNewsIds) {
  const merged = new Set([...state.seenAlertIds, ...ids]);
  if (merged.size === state.seenAlertIds.length) return;
  setState({ ...state, seenAlertIds: Array.from(merged) });
}

export function useUnreadState() {
  return useSyncExternalStore(subscribe, getSnapshot, getSnapshot);
}
