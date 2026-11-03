import { describe, expect, it } from 'vitest';
import { getPortfolioData } from './portfolio-data';

/** Verify that selecting a locale returns the matching CV profile and content. */
function selectsLocalizedPortfolioContent(): void {
  const polishPortfolio = getPortfolioData('pl');
  const englishPortfolio = getPortfolioData('en');

  expect(polishPortfolio.profile.location).toBe('Polska');
  expect(englishPortfolio.profile.location).toBe('Poland');
  expect(polishPortfolio.experience[0].period).toContain('obecnie');
  expect(englishPortfolio.experience[0].period).toContain('present');
}

describe('portfolio data selection', () => {
  it('selects localized CV content', selectsLocalizedPortfolioContent);
});
