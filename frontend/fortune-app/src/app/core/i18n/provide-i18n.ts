import { provideHttpClient } from '@angular/common/http';
import { EnvironmentProviders, isDevMode, Provider } from '@angular/core';
import { provideTransloco } from '@jsverse/transloco';
import { AVAILABLE_LANGUAGES, DEFAULT_LANGUAGE } from './languages';
import { TranslocoHttpLoader } from './transloco-http-loader';

export function provideI18n(): (Provider | EnvironmentProviders)[] {
  return [
    provideHttpClient(),
    provideTransloco({
      config: {
        availableLangs: [...AVAILABLE_LANGUAGES],
        defaultLang: DEFAULT_LANGUAGE,
        fallbackLang: DEFAULT_LANGUAGE,
        reRenderOnLangChange: true,
        prodMode: !isDevMode(),
      },
      loader: TranslocoHttpLoader,
    }),
  ];
}
