import { HttpErrorResponse, HttpStatusCode } from '@angular/common/http';
import {
  afterNextRender,
  ChangeDetectionStrategy,
  Component,
  computed,
  DestroyRef,
  inject,
  Injector,
  signal,
  viewChild,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatButtonToggleChange, MatButtonToggleModule } from '@angular/material/button-toggle';
import { TranslocoPipe } from '@jsverse/transloco';
import { Subscription } from 'rxjs';
import { LanguageService } from '../../core/i18n/language.service';
import { CardDeck } from './card-deck/card-deck';
import { ChoiceBar, DrawError } from './choice-bar/choice-bar';
import { SPREAD_POSITIONS, TarotApi, TarotReading, TarotSpread } from './tarot-api';
import { TAROT_DECK } from './tarot-cards';
import { TarotResult } from './tarot-result/tarot-result';
import { toggleCard } from './tarot-selection';

type DrawState =
  | { readonly kind: 'choosing' }
  | { readonly kind: 'opening' }
  | { readonly kind: 'failed'; readonly error: DrawError }
  | { readonly kind: 'done'; readonly reading: TarotReading };

/**
 * The user chooses face-down cards; the server decides at random which card each one is when they
 * are opened (docs/01-product-concept.md, Tarot). The i-th reading belongs to the i-th card chosen.
 */
@Component({
  selector: 'app-tarot-page',
  imports: [MatButtonToggleModule, TranslocoPipe, CardDeck, ChoiceBar, TarotResult],
  templateUrl: './tarot-page.html',
  styleUrl: './tarot-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TarotPage {
  protected readonly language = inject(LanguageService);
  protected readonly deckSize = TAROT_DECK.length;
  protected readonly spreads: readonly TarotSpread[] = ['one_card', 'three_cards'];

  protected readonly spread = signal<TarotSpread>('three_cards');
  protected readonly chosen = signal<readonly number[]>([]);
  protected readonly positions = computed(() => SPREAD_POSITIONS[this.spread()]);
  protected readonly state = signal<DrawState>({ kind: 'choosing' });
  protected readonly isOpening = computed(() => this.state().kind === 'opening');
  protected readonly error = computed(() => {
    const state = this.state();
    return state.kind === 'failed' ? state.error : null;
  });
  protected readonly reading = computed(() => {
    const state = this.state();
    return state.kind === 'done' ? state.reading : null;
  });

  private readonly api = inject(TarotApi);
  private readonly injector = inject(Injector);
  private readonly destroyRef = inject(DestroyRef);
  private readonly result = viewChild(TarotResult);
  private request: Subscription | null = null;

  protected changeSpread(change: MatButtonToggleChange): void {
    this.spread.set(change.value as TarotSpread);
    this.startOver();
  }

  protected pressCard(index: number): void {
    this.chosen.update((chosen) => toggleCard(chosen, index, this.positions().length));
  }

  /** "Shuffle" and "Choose again": clears the chosen cards and stops a reading in progress. */
  protected startOver(): void {
    this.request?.unsubscribe();
    this.chosen.set([]);
    this.state.set({ kind: 'choosing' });
  }

  /** "Read the cards", and "Try again" after a failure, which keeps the chosen cards. */
  protected open(): void {
    this.state.set({ kind: 'opening' });
    this.request = this.api
      .draw(this.spread())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (reading) => this.showReading(reading),
        error: (error: unknown) => this.state.set({ kind: 'failed', error: drawErrorOf(error) }),
      });
  }

  private showReading(reading: TarotReading): void {
    this.state.set({ kind: 'done', reading });
    afterNextRender({ write: () => this.result()?.showFromTop() }, { injector: this.injector });
  }
}

function drawErrorOf(error: unknown): DrawError {
  if (!(error instanceof HttpErrorResponse)) {
    return 'server';
  }
  // Status 0 means no answer arrived: the device is offline or the API is not running.
  if (error.status === 0) {
    return 'network';
  }
  return error.status === HttpStatusCode.TooManyRequests ? 'tooMany' : 'server';
}
