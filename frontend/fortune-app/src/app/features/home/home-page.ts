import { ChangeDetectionStrategy, Component } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { TranslocoPipe } from '@jsverse/transloco';
import { MVP_DIVINATION_SYSTEMS } from './divination-systems';

@Component({
  selector: 'app-home-page',
  imports: [MatCardModule, TranslocoPipe],
  templateUrl: './home-page.html',
  styleUrl: './home-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HomePage {
  protected readonly systems = MVP_DIVINATION_SYSTEMS;
}
