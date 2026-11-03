import itemTemplate from './education-item.html?raw';
import template from './education.html?raw';
import { education } from '../../../data/portfolio.pl';
import { renderTemplate } from '../../../services/template';

/** Render the education portion of the CV from its HTML templates and sample data. */
export function renderEducation(): string {
  const items = education.map((item) => renderTemplate(itemTemplate, item)).join('');

  return renderTemplate(template, {}, items);
}
