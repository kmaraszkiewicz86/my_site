import { describe, expect, it } from 'vitest';
import { renderCvDocument } from './cv-document';
import { getLocaleMessages } from '../../services/localization';
import { createPortfolioFixture } from '../../../../../tests/fixtures/portfolio';

/** Verify that profile text is escaped before insertion into the PDF source HTML. */
function escapesProfileText(): void {
  // Arrange
  const portfolio = createPortfolioFixture();
  portfolio.profile.summary = `Test <script>alert("test")</script> & 'text'.`;

  // Act
  const markup = renderCvDocument({ locale: 'en', messages: getLocaleMessages('en'), portfolio });

  // Assert
  expect(markup).toContain(
    'Test &lt;script&gt;alert(&quot;test&quot;)&lt;/script&gt; &amp; &#39;text&#39;.',
  );
  expect(markup).not.toContain('<script>');
}

/** Verify that the optional project block is rendered only when projects are supplied. */
function conditionallyRendersProjects(): void {
  // Arrange
  const portfolio = createPortfolioFixture();
  const context = { locale: 'en' as const, messages: getLocaleMessages('en'), portfolio };

  // Act
  const markupWithProjects = renderCvDocument(context);
  portfolio.experience[0].projects = [];
  const markupWithoutProjects = renderCvDocument(context);

  // Assert
  expect(markupWithProjects).toContain('class="cv-projects"');
  expect(markupWithoutProjects).not.toContain('class="cv-projects"');
  expect(markupWithoutProjects).not.toContain('{{');
}

/** Verify that missing optional fields are rendered without errors or unresolved placeholders. */
function handlesMissingOptionalFields(): void {
  // Arrange
  const portfolio = createPortfolioFixture();
  portfolio.experience = [
    { period: '2000', title: 'Sample Role', organization: 'Example Company' },
  ];

  // Act
  const markup = renderCvDocument({ locale: 'en', messages: getLocaleMessages('en'), portfolio });

  // Assert
  expect(markup).not.toContain('undefined');
  expect(markup).not.toContain('{{');
  expect(markup).not.toContain('class="cv-projects"');
}

describe('CV document rendering', () => {
  it('escapes profile text', escapesProfileText);
  it('conditionally renders projects', conditionallyRendersProjects);
  it('handles missing optional fields', handlesMissingOptionalFields);
});
