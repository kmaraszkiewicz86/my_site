import template from './intro-banner.html?raw';
import type { LanguageRenderContext } from '../../models/localization';
import { renderTemplate } from '../../../../shared/services/template';

/** Render the introductory banner from its HTML component. */
export function renderIntroBanner(context: LanguageRenderContext): string {
  return renderTemplate(template, { ...context.messages, ...context.portfolio.profile });
}
