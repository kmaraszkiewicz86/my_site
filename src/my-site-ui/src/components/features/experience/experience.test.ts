import { describe, expect, it } from 'vitest';
import { renderExperience } from './experience';
import { getLocaleMessages } from '../../../services/localization';
import { createPortfolioFixture } from '../../../../tests/fixtures/portfolio';

/** Verify that details start collapsed and their summary counts the supplied sample duties. */
function rendersCollapsedDetailsWithDutyCount(): void {
  // Arrange
  const portfolio = createPortfolioFixture();
  const messages = getLocaleMessages('en');

  // Act
  const markup = renderExperience({ locale: 'en', messages, portfolio });

  // Assert
  expect(markup).toContain('<details class="experience-details">');
  expect(markup).not.toMatch(/<details[^>]*\bopen\b/);
  expect(markup).toContain(`<summary>${messages.experienceResponsibilitiesLabel} (2)</summary>`);
}

/** Verify that the projects section is omitted when no projects are supplied. */
function conditionallyRendersProjects(): void {
  // Arrange
  const portfolio = createPortfolioFixture();
  const context = { locale: 'en' as const, messages: getLocaleMessages('en'), portfolio };

  // Act
  const markupWithProjects = renderExperience(context);
  portfolio.experience[0].projects = [];
  const markupWithoutProjects = renderExperience(context);

  // Assert
  expect(markupWithProjects).toContain('class="experience-projects-block"');
  expect(markupWithoutProjects).not.toContain('class="experience-projects-block"');
}

/** Verify that absent optional lists default to empty lists without breaking rendering. */
function handlesMissingOptionalLists(): void {
  // Arrange
  const portfolio = createPortfolioFixture();
  portfolio.experience[0].responsibilities = undefined;
  portfolio.experience[0].skills = undefined;
  portfolio.experience[0].projects = undefined;
  const messages = getLocaleMessages('en');

  // Act
  const markup = renderExperience({ locale: 'en', messages, portfolio });

  // Assert
  expect(markup).toContain(`<summary>${messages.experienceResponsibilitiesLabel} (0)</summary>`);
  expect(markup).not.toContain('class="experience-projects-block"');
  expect(markup).not.toContain('undefined');
  expect(markup).not.toContain('{{');
}

describe('experience rendering', () => {
  it('renders collapsed details with a duty count', rendersCollapsedDetailsWithDutyCount);
  it('conditionally renders projects', conditionallyRendersProjects);
  it('handles missing optional lists', handlesMissingOptionalLists);
});
