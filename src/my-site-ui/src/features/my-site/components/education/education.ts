import itemTemplate from './education-item.html?raw';
import template from './education.html?raw';
import type { LanguageRenderContext } from '../../models/localization';
import { renderTemplate } from '../../../../shared/services/template';

/** Render the education portion of the CV from its HTML templates and sample data. */
export function renderEducation(context: LanguageRenderContext): string {
  const items = context.portfolio.education
    .map((item) => renderTemplate(itemTemplate, item))
    .join('');

  return renderTemplate(template, context.messages, items);
}
