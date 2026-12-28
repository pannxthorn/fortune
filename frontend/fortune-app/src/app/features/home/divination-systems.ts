export interface DivinationSystemSummary {
  readonly key: string;
  readonly countryKey: string;
}

export const MVP_DIVINATION_SYSTEMS: readonly DivinationSystemSummary[] = [
  { key: 'tarot', countryKey: 'italy' },
  { key: 'omikuji', countryKey: 'japan' },
  { key: 'luckyColor', countryKey: 'thailand' },
  { key: 'mahathaksa', countryKey: 'thailand' },
  { key: 'saju', countryKey: 'korea' },
];
