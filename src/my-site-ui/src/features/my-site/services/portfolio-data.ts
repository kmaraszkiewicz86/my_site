import { englishPortfolio } from '../data/portfolio.en';
import { polishPortfolio } from '../data/portfolio.pl';
import type { Locale } from '../models/localization';
import type { PortfolioData } from '../models/portfolio';

/** Select the localized CV and portfolio content for the requested language. */
export function getPortfolioData(locale: Locale): PortfolioData {
  return locale === 'en' ? englishPortfolio : polishPortfolio;
}
