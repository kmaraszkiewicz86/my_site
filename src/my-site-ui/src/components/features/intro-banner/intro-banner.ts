import template from './intro-banner.html?raw';
import { profile } from '../../../data/portfolio.pl';
import { renderTemplate } from '../../../services/template';

/** Render the introductory banner from its HTML component. */
export function renderIntroBanner(): string {
  return renderTemplate(template, profile);
}
