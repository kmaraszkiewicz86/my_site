import template from './footer.html?raw';
import type { LanguageRenderContext } from '../../models/localization';
import { renderTemplate } from '../../../../shared/services/template';

/** Render the page footer from its separate HTML template. */
export function renderFooter(context: LanguageRenderContext): string {
  return renderTemplate(template, { ...context.messages, ...context.portfolio.profile });
}
