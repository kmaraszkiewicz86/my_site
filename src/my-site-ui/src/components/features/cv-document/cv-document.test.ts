import { describe, expect, it } from 'vitest';
import { renderCvDocument } from './cv-document';
import { getLocaleMessages } from '../../../services/localization';
import { getPortfolioData } from '../../../services/portfolio-data';

/** Verify that the English PDF source includes all CV data and work responsibilities. */
function rendersCompleteEnglishCvData(): void {
  const locale = 'en';
  const portfolio = getPortfolioData(locale);
  const markup = renderCvDocument({
    locale,
    messages: getLocaleMessages(locale),
    portfolio,
  });

  expect(markup).toContain(portfolio.profile.name);
  expect(markup).toContain(portfolio.profile.summary);
  portfolio.experience.forEach((item) =>
    item.responsibilities?.forEach((responsibility) => expect(markup).toContain(responsibility)),
  );
  expect(markup).toContain(portfolio.education[0].organization);
  expect(markup).toContain(portfolio.skills[0]);
  expect(markup).not.toContain('{{');
}

/** Verify that the Polish PDF source uses the complete Polish CV content. */
function rendersCompletePolishCvData(): void {
  const locale = 'pl';
  const portfolio = getPortfolioData(locale);
  const markup = renderCvDocument({
    locale,
    messages: getLocaleMessages(locale),
    portfolio,
  });

  expect(markup).toContain(portfolio.profile.name);
  expect(markup).toContain(portfolio.profile.summary);
  portfolio.experience.forEach((item) =>
    item.responsibilities?.forEach((responsibility) => expect(markup).toContain(responsibility)),
  );
  expect(markup).toContain(portfolio.education[0].organization);
  expect(markup).toContain(portfolio.skills[0]);
  expect(markup).not.toContain('{{');
}

describe('CV document rendering', () => {
  it('renders the complete English CV data', rendersCompleteEnglishCvData);
  it('renders the complete Polish CV data', rendersCompletePolishCvData);
});
