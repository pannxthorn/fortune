import {
  ChangeDetectionStrategy,
  Component,
  computed,
  ElementRef,
  input,
  output,
  signal,
  viewChildren,
} from '@angular/core';
import { TranslocoPipe } from '@jsverse/transloco';
import { SpreadPosition } from '../tarot-api';

/** Above this many cards the rows overlap on desktop too, so 78 cards still fit on one screen. */
const LARGE_DECK = 22;

/**
 * The whole deck face down. The deck is one tab stop: arrow keys, Home and End move between cards,
 * and Space or Enter presses the card, like a toolbar.
 */
@Component({
  selector: 'app-card-deck',
  imports: [TranslocoPipe],
  templateUrl: './card-deck.html',
  styleUrl: './card-deck.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '[class.large]': 'size() > largeDeck', '[class.full]': 'isFull()' },
})
export class CardDeck {
  readonly size = input.required<number>();
  /** Deck indexes in the order they were chosen. */
  readonly chosen = input.required<readonly number[]>();
  /** The position each choice stands for, in choosing order. Its length is how many cards to choose. */
  readonly positions = input.required<readonly SpreadPosition[]>();
  /** True while the chosen cards are being opened. */
  readonly locked = input(false);
  readonly cardPress = output<number>();

  protected readonly largeDeck = LARGE_DECK;
  protected readonly indexes = computed(() => Array.from({ length: this.size() }, (_, i) => i));
  protected readonly isFull = computed(() => this.chosen().length >= this.positions().length);
  protected readonly focusIndex = signal(0);

  private readonly buttons = viewChildren<ElementRef<HTMLButtonElement>>('card');

  protected positionOf(index: number): SpreadPosition | null {
    const order = this.chosen().indexOf(index);
    return order < 0 ? null : this.positions()[order];
  }

  protected isUnavailable(index: number): boolean {
    return this.locked() || (this.isFull() && !this.chosen().includes(index));
  }

  protected press(index: number): void {
    this.focusIndex.set(index);
    if (!this.isUnavailable(index)) {
      this.cardPress.emit(index);
    }
  }

  protected moveFocus(event: KeyboardEvent, index: number): void {
    const target = keyTarget(event.key, index, this.size());
    if (target === null) {
      return;
    }
    event.preventDefault();
    this.focusIndex.set(target);
    this.buttons()[target].nativeElement.focus();
  }
}

function keyTarget(key: string, index: number, size: number): number | null {
  switch (key) {
    case 'ArrowRight':
    case 'ArrowDown':
      return Math.min(index + 1, size - 1);
    case 'ArrowLeft':
    case 'ArrowUp':
      return Math.max(index - 1, 0);
    case 'Home':
      return 0;
    case 'End':
      return size - 1;
    default:
      return null;
  }
}
