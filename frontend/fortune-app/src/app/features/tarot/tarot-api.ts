import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../../core/api/api-base-url';
import { Language } from '../../core/i18n/languages';

export type TarotSpread = 'one_card' | 'three_cards';

export type SpreadPosition = 'only' | 'past' | 'present' | 'future';

export interface TarotReadingCard {
  readonly position: SpreadPosition;
  readonly cardCode: string;
  readonly isReversed: boolean;
  /** The reading in every app language, so switching language keeps the same cards. */
  readonly text: Readonly<Record<Language, string>>;
}

export interface TarotReading {
  readonly spread: TarotSpread;
  /** In the order of the spread's positions, which is also the order the cards were chosen in. */
  readonly cards: readonly TarotReadingCard[];
}

export const SPREAD_POSITIONS: Readonly<Record<TarotSpread, readonly SpreadPosition[]>> = {
  one_card: ['only'],
  three_cards: ['past', 'present', 'future'],
};

/** POST /api/divination/tarot/draws, described in docs/02-architecture.md (Tarot draw). */
@Injectable({ providedIn: 'root' })
export class TarotApi {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(API_BASE_URL);

  draw(spread: TarotSpread): Observable<TarotReading> {
    return this.http.post<TarotReading>(`${this.baseUrl}/api/divination/tarot/draws`, { spread });
  }
}
