export const AVAILABLE_LANGUAGES = ['th', 'en'] as const;

export type Language = (typeof AVAILABLE_LANGUAGES)[number];

export const DEFAULT_LANGUAGE: Language = 'th';
