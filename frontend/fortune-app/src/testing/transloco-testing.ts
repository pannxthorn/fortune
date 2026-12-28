import { TranslocoTestingModule } from '@jsverse/transloco';
import en from '../assets/i18n/en.json';
import th from '../assets/i18n/th.json';
import { AVAILABLE_LANGUAGES, DEFAULT_LANGUAGE } from '../app/core/i18n/languages';

export function translocoTesting() {
  return TranslocoTestingModule.forRoot({
    langs: { th, en },
    translocoConfig: {
      availableLangs: [...AVAILABLE_LANGUAGES],
      defaultLang: DEFAULT_LANGUAGE,
      reRenderOnLangChange: true,
    },
    preloadLangs: true,
  });
}
