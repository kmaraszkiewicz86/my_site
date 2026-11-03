import template from './header.html?raw';
import { profile } from '../../../data/portfolio.pl';
import { renderTemplate } from '../../../services/template';

/** Render the main navigation from its separate HTML component. */
export function renderHeader(): string {
  return renderTemplate(template, profile);
}
