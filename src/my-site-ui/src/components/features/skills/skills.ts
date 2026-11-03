import template from './skills.html?raw';
import { skills } from '../../../data/portfolio.pl';
import { renderTemplate } from '../../../services/template';

/** Render the skills portion of the CV from its HTML template and sample data. */
export function renderSkills(): string {
  const items = skills.map((skill) => `<span>${skill}</span>`).join('');

  return renderTemplate(template, {}, items);
}
