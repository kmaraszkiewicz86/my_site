import { describe, expect, it } from 'vitest';
import { renderExperience } from './experience';
import { getLocaleMessages } from '../../../services/localization';
import { getPortfolioData } from '../../../services/portfolio-data';

/** Verify that rendering preserves all work-history duties and role details. */
function rendersCompleteEnglishWorkHistory(): void {
  const locale = 'en';
  const markup = renderExperience({
    locale,
    messages: getLocaleMessages(locale),
    portfolio: getPortfolioData(locale),
  });

  expect(markup.match(/class="timeline-item"/g)).toHaveLength(8);
  expect(markup.match(/class="experience-details"/g)).toHaveLength(8);
  expect(markup).toContain('Show full details (19)');
  expect(markup).not.toContain('<details class="experience-details" open>');
  expect(markup).toContain(
    'Collaborating with the Scrum team, including participation in planning, refinements, daily meetings, reviews, and retrospectives.',
  );
  expect(markup).toContain('Creating websites using the PHP language and the .NET framework');
  expect(markup).toContain('Microsoft SharePoint');
  expect(markup).toContain('Fresenius Medical Care');
  expect(markup).toContain('Microsoft SQL Server');
  expect(markup).toContain('Microsoft Azure');
  expect(markup).toContain('xUnit');
  expect(markup).toContain('Azure AI Foundry');
  expect(markup).toContain(
    'Develops .NET and Angular features and services across Azure, including AI solutions, Azure Functions, AI Search and document processing.',
  );
  expect(markup).not.toContain('{{');
}

/** Verify that the Polish version contains translated duties for the same roles. */
function rendersCompletePolishWorkHistory(): void {
  const locale = 'pl';
  const markup = renderExperience({
    locale,
    messages: getLocaleMessages(locale),
    portfolio: getPortfolioData(locale),
  });

  expect(markup.match(/class="timeline-item"/g)).toHaveLength(8);
  expect(markup.match(/class="experience-details"/g)).toHaveLength(8);
  expect(markup).toContain('Pokaż pełny opis (19)');
  expect(markup).not.toContain('<details class="experience-details" open>');
  expect(markup).toContain(
    'Współpraca z zespołem Scrum, w tym udział w planowaniu, refinementach, spotkaniach daily, przeglądach i retrospektywach.',
  );
  expect(markup).toContain(
    'Odpowiedzialność za utrzymanie aplikacji oraz wdrażanie nowych funkcjonalności z użyciem SharePoint.',
  );
  expect(markup).toContain('Fresenius Medical Care');
  expect(markup).toContain(
    'Rozwój funkcjonalności i usług w .NET oraz Angularze w środowisku Azure',
  );
  expect(markup).not.toContain('{{');
}

describe('experience rendering', () => {
  it('renders the full English work history', rendersCompleteEnglishWorkHistory);
  it('renders the full Polish work history', rendersCompletePolishWorkHistory);
});
