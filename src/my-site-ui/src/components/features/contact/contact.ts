import template from './contact.html?raw';
import { profile } from '../../../data/portfolio.pl';
import { renderTemplate } from '../../../services/template';

/** Render the contact links from their HTML component. */
export function renderContact(): string {
  return renderTemplate(template, profile);
}
