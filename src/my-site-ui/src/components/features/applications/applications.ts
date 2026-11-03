import template from './applications.html?raw';
import { applications } from '../../../data/portfolio.pl';
import { renderShowcase } from '../showcase-card/showcase-card';
import { renderTemplate } from '../../../services/template';

/** Render the applications section from its HTML template and sample data. */
export function renderApplications(): string {
  return renderTemplate(template, {}, renderShowcase(applications));
}
