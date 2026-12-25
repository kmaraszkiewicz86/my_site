import template from './skills.html?raw';
import itemTemplate from './skill-item.html?raw';
import type { LanguageRenderContext } from '../../models/localization';
import { renderTemplate } from '../../../../shared/services/template';

/** Render the skills portion of the CV from its HTML template and sample data. */
export function renderSkills(context: LanguageRenderContext): string {
  const items = context.portfolio.skills
    .map((skill) => renderTemplate(itemTemplate, { skill }))
    .join('');

  return renderTemplate(template, context.messages, items);
}
