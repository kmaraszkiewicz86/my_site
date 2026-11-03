import template from './publications.html?raw';
import { publications } from '../../../data/portfolio.pl';
import { renderShowcase } from '../showcase-card/showcase-card';
import { renderTemplate } from '../../../services/template';

/** Render the publication section from its HTML template and sample data. */
export function renderPublications(): string {
  return renderTemplate(template, {}, renderShowcase(publications));
}
