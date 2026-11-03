import itemTemplate from './experience-item.html?raw';
import template from './experience.html?raw';
import { experience } from '../../../data/portfolio.pl';
import { renderTemplate } from '../../../services/template';

/** Render the work history timeline from its HTML templates and sample data. */
export function renderExperience(): string {
  const items = experience.map((item) => renderTemplate(itemTemplate, item)).join('');

  return renderTemplate(template, {}, items);
}
