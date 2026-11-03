import template from './footer.html?raw';
import { profile } from '../../../data/portfolio.pl';
import { renderTemplate } from '../../../services/template';

/** Render the page footer from its separate HTML template. */
export function renderFooter(): string {
  return renderTemplate(template, profile);
}
