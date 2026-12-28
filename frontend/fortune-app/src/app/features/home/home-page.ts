import { ChangeDetectionStrategy, Component } from '@angular/core';
import { TranslocoPipe } from '@jsverse/transloco';
import { systemsWithAccess } from './divination-systems';
import { SystemCard } from './system-card/system-card';

@Component({
  selector: 'app-home-page',
  imports: [TranslocoPipe, SystemCard],
  templateUrl: './home-page.html',
  styleUrl: './home-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HomePage {
  protected readonly freeSystems = systemsWithAccess('free');
  protected readonly membersSystems = systemsWithAccess('members');
}
