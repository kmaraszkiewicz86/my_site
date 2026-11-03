import template from './packages.html?raw';
import { packages } from '../../../data/portfolio.pl';
import { renderShowcase } from '../showcase-card/showcase-card';
import { renderTemplate } from '../../../services/template';

/** Render the package section from its HTML template and sample data. */
export function renderPackages(): string {
  return renderTemplate(template, {}, renderShowcase(packages));
}
