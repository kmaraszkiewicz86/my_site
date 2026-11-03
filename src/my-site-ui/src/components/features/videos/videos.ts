import template from './videos.html?raw';
import { videos } from '../../../data/portfolio.pl';
import { renderShowcase } from '../showcase-card/showcase-card';
import { renderTemplate } from '../../../services/template';

/** Render the archived video section from its local HTML component. */
export function renderVideos(): string {
  return renderTemplate(template, {}, renderShowcase(videos));
}
