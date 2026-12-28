export interface TarotCardInfo {
  /** The API's card code, also the key of the card's name in the translation files. */
  readonly code: string;
  readonly numeral: string;
}

/** The cards that have readings. Plan PR 12 adds the 56 Minor Arcana, which makes the deck 78 cards. */
export const TAROT_DECK: readonly TarotCardInfo[] = [
  { code: 'the_fool', numeral: '0' },
  { code: 'the_magician', numeral: 'I' },
  { code: 'the_high_priestess', numeral: 'II' },
  { code: 'the_empress', numeral: 'III' },
  { code: 'the_emperor', numeral: 'IV' },
  { code: 'the_hierophant', numeral: 'V' },
  { code: 'the_lovers', numeral: 'VI' },
  { code: 'the_chariot', numeral: 'VII' },
  { code: 'strength', numeral: 'VIII' },
  { code: 'the_hermit', numeral: 'IX' },
  { code: 'wheel_of_fortune', numeral: 'X' },
  { code: 'justice', numeral: 'XI' },
  { code: 'the_hanged_man', numeral: 'XII' },
  { code: 'death', numeral: 'XIII' },
  { code: 'temperance', numeral: 'XIV' },
  { code: 'the_devil', numeral: 'XV' },
  { code: 'the_tower', numeral: 'XVI' },
  { code: 'the_star', numeral: 'XVII' },
  { code: 'the_moon', numeral: 'XVIII' },
  { code: 'the_sun', numeral: 'XIX' },
  { code: 'judgement', numeral: 'XX' },
  { code: 'the_world', numeral: 'XXI' },
];

/** Scans of the 1909 deck; the source of each file is in src/assets/tarot/cards/SOURCES.md. */
export function cardImageUrl(code: string): string {
  return `assets/tarot/cards/${code}.webp`;
}
