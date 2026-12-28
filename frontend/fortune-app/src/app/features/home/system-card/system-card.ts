import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { RouterLink } from '@angular/router';
import { TranslocoPipe } from '@jsverse/transloco';
import { DivinationSystemSummary } from '../divination-systems';

@Component({
  selector: 'app-system-card',
  imports: [MatCardModule, RouterLink, TranslocoPipe],
  templateUrl: './system-card.html',
  styleUrl: './system-card.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '[class.members]': 'isForMembers()' },
})
export class SystemCard {
  readonly system = input.required<DivinationSystemSummary>();

  protected readonly isForMembers = computed(() => this.system().access === 'members');
  protected readonly illustrationUrl = computed(
    () => `assets/illustrations/${this.system().illustration}.svg`,
  );
}
