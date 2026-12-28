export type Access = 'free' | 'members';

export interface DivinationSystemSummary {
  readonly key: string;
  readonly countryKey: string;
  readonly access: Access;
  /** File name in src/assets/illustrations, without the .svg extension. */
  readonly illustration: string;
  /** The page of a system that is ready. Systems without one show "coming soon". */
  readonly route?: string;
}

export const MVP_DIVINATION_SYSTEMS: readonly DivinationSystemSummary[] = [
  { key: 'tarot', countryKey: 'italy', access: 'free', illustration: 'tarot', route: '/tarot' },
  { key: 'omikuji', countryKey: 'japan', access: 'free', illustration: 'omikuji' },
  { key: 'luckyColor', countryKey: 'thailand', access: 'members', illustration: 'lucky-color' },
  { key: 'mahathaksa', countryKey: 'thailand', access: 'members', illustration: 'mahathaksa' },
  { key: 'saju', countryKey: 'korea', access: 'members', illustration: 'saju' },
];

export function systemsWithAccess(access: Access): readonly DivinationSystemSummary[] {
  return MVP_DIVINATION_SYSTEMS.filter((system) => system.access === access);
}
