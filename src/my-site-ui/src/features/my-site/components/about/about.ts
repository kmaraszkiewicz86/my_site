import template from './about.html?raw';
import type { LanguageRenderContext } from '../../models/localization';
import { renderTemplate } from '../../../../shared/services/template';

/** Render the profile summary from its HTML component. */
export function renderAbout(context: LanguageRenderContext): string {
  return renderTemplate(template, { ...context.messages, ...context.portfolio.profile });
}
