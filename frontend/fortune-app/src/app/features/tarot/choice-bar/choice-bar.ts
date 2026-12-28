import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { TranslocoPipe } from '@jsverse/transloco';

export type DrawError = 'network' | 'tooMany' | 'server';

/** The count of chosen cards and the buttons under the deck. It sticks to the bottom of the window. */
@Component({
  selector: 'app-choice-bar',
  imports: [TranslocoPipe],
  templateUrl: './choice-bar.html',
  styleUrl: './choice-bar.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ChoiceBar {
  readonly count = input.required<number>();
  readonly total = input.required<number>();
  readonly opening = input(false);
  readonly error = input<DrawError | null>(null);
  readonly shuffle = output();
  readonly read = output();

  protected readonly canRead = computed(() => this.count() === this.total() && !this.opening());
  protected readonly readLabel = computed(() => {
    if (this.opening()) {
      return 'tarot.opening';
    }
    return this.error() ? 'tarot.retry' : 'tarot.read';
  });
}
