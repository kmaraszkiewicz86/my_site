import template from './contact.html?raw';
import type { LanguageRenderContext } from '../../models/localization';
import { renderTemplate } from '../../../../shared/services/template';

/** Render the contact links from their HTML component. */
export function renderContact(context: LanguageRenderContext): string {
  return renderTemplate(template, { ...context.messages, ...context.portfolio.profile });
}
