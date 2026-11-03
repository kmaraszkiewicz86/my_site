import template from './about.html?raw';
import { profile } from '../../../data/portfolio.pl';
import { renderTemplate } from '../../../services/template';

/** Render the profile summary from its HTML component. */
export function renderAbout(): string {
  return renderTemplate(template, profile);
}
