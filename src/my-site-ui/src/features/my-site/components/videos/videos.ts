import template from './videos.html?raw';
import type { LanguageRenderContext } from '../../models/localization';
import { renderShowcase } from '../showcase-card/showcase-card';
import { renderTemplate } from '../../../../shared/services/template';

/** Render the archived video section from its local HTML component. */
export function renderVideos(context: LanguageRenderContext): string {
  return renderTemplate(template, context.messages, renderShowcase(context.portfolio.videos));
}
