import template from './packages.html?raw';
import type { LanguageRenderContext } from '../../models/localization';
import { renderShowcase } from '../showcase-card/showcase-card';
import { renderTemplate } from '../../../../shared/services/template';

/** Render the package section from its HTML template and sample data. */
export function renderPackages(context: LanguageRenderContext): string {
  return renderTemplate(template, context.messages, renderShowcase(context.portfolio.packages));
}
