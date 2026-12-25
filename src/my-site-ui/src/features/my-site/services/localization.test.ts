import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import {
  getCurrentLocale,
  getLocaleMessages,
  setCurrentLocale,
  toggleCurrentLocale,
} from './localization';

const storageMock = {
  getItem: vi.fn(),
  setItem: vi.fn(),
} as unknown as Storage;

/** Install isolated browser storage for localization service tests. */
function installStorageMock(): void {
  vi.stubGlobal('localStorage', storageMock);
  setCurrentLocale('pl');
  vi.mocked(storageMock.setItem).mockClear();
}

/** Restore browser globals and reset the in-memory language after each test. */
function resetLocalizationState(): void {
  vi.unstubAllGlobals();
  setCurrentLocale('en');
  vi.clearAllMocks();
}

/** Verify that language toggling updates the active language and browser storage. */
function togglesAndPersistsTheSelectedLanguage(): void {
  const selectedLocale = toggleCurrentLocale();
  const restoredLocale = toggleCurrentLocale();

  expect(selectedLocale).toBe('en');
  expect(restoredLocale).toBe('pl');
  expect(getCurrentLocale()).toBe('pl');
  expect(storageMock.setItem).toHaveBeenNthCalledWith(1, 'portfolio-language', 'en');
  expect(storageMock.setItem).toHaveBeenLastCalledWith('portfolio-language', 'pl');
}

/** Verify that the selected locale receives its matching interface translations. */
function returnsTranslationsForTheRequestedLanguage(): void {
  expect(getLocaleMessages('pl').navAbout).toBe('O mnie');
  expect(getLocaleMessages('en').navAbout).toBe('About');
}

/** Verify that a missing saved preference defaults to English. */
async function defaultsToEnglishWithoutSavedPreference(): Promise<void> {
  vi.stubGlobal('localStorage', {
    getItem: vi.fn().mockReturnValue(null),
    setItem: vi.fn(),
  });
  vi.resetModules();

  const localization = await import('./localization');

  expect(localization.getCurrentLocale()).toBe('en');
}

describe('localization service', () => {
  beforeEach(installStorageMock);
  afterEach(resetLocalizationState);

  it('toggles and persists the selected language', togglesAndPersistsTheSelectedLanguage);
  it('returns translations for the requested language', returnsTranslationsForTheRequestedLanguage);
  it('defaults to English without a saved preference', defaultsToEnglishWithoutSavedPreference);
});
