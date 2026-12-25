import polishMessages from '../locales/pl.json';
import englishMessages from '../locales/en.json';
import type { Locale, LocaleMessages } from '../models/localization';

const storageKey = 'portfolio-language';

/** Read the saved language preference, defaulting to English when none is available. */
function readSavedLocale(): Locale {
  try {
    return typeof localStorage !== 'undefined' && localStorage.getItem(storageKey) === 'pl'
      ? 'pl'
      : 'en';
  } catch {
    return 'en';
  }
}

let currentLocale = readSavedLocale();

/** Return the language currently used to render the portfolio. */
export function getCurrentLocale(): Locale {
  return currentLocale;
}

/** Update the active language and persist it when browser storage is available. */
export function setCurrentLocale(locale: Locale): void {
  currentLocale = locale;

  try {
    localStorage.setItem(storageKey, locale);
  } catch {
    // Keep the language change available for the current page session.
  }
}

/** Toggle between Polish and English and return the newly active language. */
export function toggleCurrentLocale(): Locale {
  const nextLocale = currentLocale === 'pl' ? 'en' : 'pl';
  setCurrentLocale(nextLocale);

  return nextLocale;
}

/** Select the UI translation dictionary for the requested language. */
export function getLocaleMessages(locale: Locale): LocaleMessages {
  return locale === 'en' ? englishMessages : polishMessages;
}
