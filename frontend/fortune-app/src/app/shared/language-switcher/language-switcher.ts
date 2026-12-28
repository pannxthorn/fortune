import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { MatButtonToggleChange, MatButtonToggleModule } from '@angular/material/button-toggle';
import { TranslocoPipe } from '@jsverse/transloco';
import { AVAILABLE_LANGUAGES, Language } from '../../core/i18n/languages';

@Component({
  selector: 'app-language-switcher',
  imports: [MatButtonToggleModule, TranslocoPipe],
  templateUrl: './language-switcher.html',
  styleUrl: './language-switcher.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LanguageSwitcher {
  readonly language = input.required<Language>();
  readonly languageChange = output<Language>();

  protected readonly languages = AVAILABLE_LANGUAGES;

  protected onChange(change: MatButtonToggleChange): void {
    this.languageChange.emit(change.value as Language);
  }
}
