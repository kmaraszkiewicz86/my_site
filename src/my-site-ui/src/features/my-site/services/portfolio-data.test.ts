import { describe, expect, it, vi } from 'vitest';
import { getPortfolioData } from './portfolio-data';
import { englishPortfolio } from '../data/portfolio.en';
import { polishPortfolio } from '../data/portfolio.pl';

/** Replace the English production dataset with a fresh fictional fixture. */
async function mockEnglishPortfolio() {
  const { createPortfolioFixture } = await import('../../../../tests/fixtures/portfolio');
  return { englishPortfolio: createPortfolioFixture() };
}

/** Replace the Polish production dataset with a separate fictional fixture. */
async function mockPolishPortfolio() {
  const { createPortfolioFixture } = await import('../../../../tests/fixtures/portfolio');
  return { polishPortfolio: createPortfolioFixture() };
}

vi.mock('../data/portfolio.en', mockEnglishPortfolio);
vi.mock('../data/portfolio.pl', mockPolishPortfolio);

/** Verify that the English locale selects the English mock rather than the Polish mock. */
function selectsEnglishDataset(): void {
  // Arrange
  const locale = 'en';

  // Act
  const result = getPortfolioData(locale);

  // Assert
  expect(result).toBe(englishPortfolio);
  expect(result).not.toBe(polishPortfolio);
}

/** Verify that the Polish locale selects the Polish mock rather than the English mock. */
function selectsPolishDataset(): void {
  // Arrange
  const locale = 'pl';

  // Act
  const result = getPortfolioData(locale);

  // Assert
  expect(result).toBe(polishPortfolio);
  expect(result).not.toBe(englishPortfolio);
}

describe('portfolio data selection', () => {
  it('selects the English mocked dataset', selectsEnglishDataset);
  it('selects the Polish mocked dataset', selectsPolishDataset);
});
