import type { Tone } from '../../../theme/tones';
import type { NewsArticle, NewsCategory } from '../types';
import { newsArticles } from './newsArticles';

/** Brief filter buckets used by Situation Brief. */
export type BriefFilter = 'all' | 'critical' | 'operational' | 'verified';

export type BriefKind = 'critical' | 'operational' | 'verified';

export const briefKindMeta: Record<
  BriefKind,
  { label: string; tone: Tone; filterLabel: string }
> = {
  critical: {
    label: 'Critical',
    tone: 'red',
    filterLabel: 'Critical',
  },
  operational: {
    label: 'Operational',
    tone: 'gold',
    filterLabel: 'Operational',
  },
  verified: {
    label: 'Verified',
    tone: 'blue',
    filterLabel: 'Verified',
  },
};

/** Map a news category onto the brief severity kind. */
export function briefKindForCategory(category: NewsCategory): BriefKind {
  if (category === 'alert') {
    return 'critical';
  }

  if (category === 'update') {
    return 'operational';
  }

  return 'verified';
}

/** Active + corrected notices only; preserve newsArticles order (newest first). */
export function getBriefArticles(): NewsArticle[] {
  return newsArticles.filter((article) => article.state !== 'withdrawn');
}

export function filterBriefArticles(
  articles: NewsArticle[],
  filter: BriefFilter,
): NewsArticle[] {
  if (filter === 'all') {
    return articles;
  }

  return articles.filter(
    (article) => briefKindForCategory(article.category) === filter,
  );
}

export function countBriefByFilter(
  articles: NewsArticle[],
  filter: BriefFilter,
): number {
  return filterBriefArticles(articles, filter).length;
}
