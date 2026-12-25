import template from './header.html?raw';
import type { LanguageRenderContext } from '../../models/localization';
import { renderTemplate } from '../../../../shared/services/template';

/** Render the main navigation from its separate HTML component. */
export function renderHeader(context: LanguageRenderContext): string {
  return renderTemplate(template, { ...context.messages, ...context.portfolio.profile });
}
