import { describe, expect, it } from 'vitest';
import { getRoute } from './router';

/** Verify that an initial portfolio fragment leaves the root route intact. */
function resolvesPortfolioAnchor(): void {
  // Arrange
  const url = new URL('https://example.test/?source=test#experience');

  // Act
  const route = getRoute(url.pathname);

  // Assert
  expect(route?.feature).toBe('my-site');
}

/** Verify that both forms of the card URL select the same page. */
function resolvesChristmasCard(): void {
  // Arrange
  const path = '/greeting-cards/christmas';

  // Act
  const route = getRoute(path);
  const withSlash = getRoute(path + '/');

  // Assert
  expect(route?.feature).toBe('greeting-cards');
  expect(withSlash).toBe(route);
}

/** Verify that an unregistered occasion cannot open another page. */
function rejectsUnknownCard(): void {
  // Arrange
  const path = '/greeting-cards/unknown';

  // Act
  const route = getRoute(path);

  // Assert
  expect(route).toBeUndefined();
}

describe('page routing', () => {
  it('resolves portfolio links with a query and a fragment', resolvesPortfolioAnchor);
  it('resolves the Christmas card with or without a trailing slash', resolvesChristmasCard);
  it('returns no page for an unknown card', rejectsUnknownCard);
});
