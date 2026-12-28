import { DOCUMENT } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  inject,
  input,
  viewChild,
} from '@angular/core';
import { TranslocoPipe } from '@jsverse/transloco';
import { Language } from '../../../core/i18n/languages';
import { cardImageUrl } from '../tarot-cards';
import { TarotReading } from '../tarot-api';

/** The chosen cards turned face up, with their readings in the current language. */
@Component({
  selector: 'app-tarot-result',
  imports: [TranslocoPipe],
  templateUrl: './tarot-result.html',
  styleUrl: './tarot-result.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TarotResult {
  readonly reading = input.required<TarotReading>();
  readonly language = input.required<Language>();

  protected readonly imageUrl = cardImageUrl;

  private readonly document = inject(DOCUMENT);
  private readonly heading = viewChild.required<ElementRef<HTMLElement>>('heading');

  /**
   * Brings the cards into view and moves focus to the hidden heading above them. On a phone the user
   * may have scrolled down the deck before pressing the button, and a screen reader starts reading
   * the result from here.
   */
  showFromTop(): void {
    const heading = this.heading().nativeElement;
    const reduceMotion = this.document.defaultView?.matchMedia?.(
      '(prefers-reduced-motion: reduce)',
    ).matches;
    heading.scrollIntoView?.({ block: 'start', behavior: reduceMotion ? 'auto' : 'smooth' });
    heading.focus({ preventScroll: true });
  }
}
