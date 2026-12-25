import template from './applications.html?raw';
import type { LanguageRenderContext } from '../../models/localization';
import { renderShowcase } from '../showcase-card/showcase-card';
import { renderTemplate } from '../../../../shared/services/template';

/** Render the applications section from its HTML template and sample data. */
export function renderApplications(context: LanguageRenderContext): string {
  return renderTemplate(template, context.messages, renderShowcase(context.portfolio.applications));
}
