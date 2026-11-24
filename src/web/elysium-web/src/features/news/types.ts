export type NewsCategory = 'alert' | 'update' | 'story' | 'elysium';

/** Where a piece of information came from. Shown on every item. */
export type SourceClassification =
  | 'official'
  | 'partner'
  | 'elysium'
  | 'corroborated';

/** `corrected` and `withdrawn` items stay visible so people can see what changed. */
export type PublicationState = 'active' | 'corrected' | 'withdrawn';

export type CoverScene =
  | 'storm'
  | 'shelter'
  | 'medical'
  | 'community'
  | 'water'
  | 'announce'
  | 'road';

export interface NewsArticle {
  id: string;
  category: NewsCategory;
  title: string;
  summary: string;
  body: string[];
  publishedLabel: string;
  source: SourceClassification;
  /** Where this applies, such as "Kandy District" or "Island-wide". */
  affectedArea: string;
  /** For alerts: when it takes effect or expires, in words. */
  effectiveLabel?: string;
  state: PublicationState;
  /** Required whenever `state` is not `active`. */
  stateNote?: string;
  scene: CoverScene;
  /** Optional per-article illustrative photograph (path under public/). */
  coverImage?: string;
  /** Alt text for coverImage; defaults to a scene-based description. */
  coverAlt?: string;
}
