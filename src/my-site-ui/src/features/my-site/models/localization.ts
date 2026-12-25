import type englishMessages from '../locales/en.json';
import type { PortfolioData } from './portfolio';

export type Locale = 'pl' | 'en';

export type LocaleMessages = typeof englishMessages;

export interface LanguageRenderContext {
  locale: Locale;
  messages: LocaleMessages;
  portfolio: PortfolioData;
}
