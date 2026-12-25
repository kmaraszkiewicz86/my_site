import template from './showcase-card.html?raw';
import type { ShowcaseItem } from '../../models/portfolio';
import { renderTemplate } from '../../../../shared/services/template';

/** Render showcase cards from a shared HTML template. */
export function renderShowcase(items: ShowcaseItem[]): string {
  return items.map((item) => renderTemplate(template, item)).join('');
}
