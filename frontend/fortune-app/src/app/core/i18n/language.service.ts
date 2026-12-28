import { DOCUMENT } from '@angular/common';
import { inject, Injectable } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { TranslocoService } from '@jsverse/transloco';
import { map } from 'rxjs';
import { DEFAULT_LANGUAGE, Language } from './languages';

@Injectable({ providedIn: 'root' })
export class LanguageService {
  private readonly transloco = inject(TranslocoService);
  private readonly document = inject(DOCUMENT);

  readonly active = toSignal(this.transloco.langChanges$.pipe(map((lang) => lang as Language)), {
    initialValue: DEFAULT_LANGUAGE,
  });

  use(language: Language): void {
    this.transloco.setActiveLang(language);
    // Screen readers choose their voice from the lang attribute of <html>.
    this.document.documentElement.lang = language;
  }
}
