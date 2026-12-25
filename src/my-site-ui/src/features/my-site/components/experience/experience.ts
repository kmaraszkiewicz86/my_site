import itemTemplate from './experience-item.html?raw';
import projectTemplate from './experience-projects.html?raw';
import projectItemTemplate from './experience-project-item.html?raw';
import responsibilityTemplate from './experience-responsibility.html?raw';
import skillTemplate from './experience-skill.html?raw';
import template from './experience.html?raw';
import type { LanguageRenderContext } from '../../models/localization';
import type { TimelineItem } from '../../models/portfolio';
import { renderTemplate } from '../../../../shared/services/template';

/** Render one work-history entry with its complete duties and skill tags. */
function renderExperienceItem(item: TimelineItem, context: LanguageRenderContext): string {
  const { responsibilities = [], skills = [], projects = [], ...itemValues } = item;
  const responsibilityMarkup = responsibilities
    .map((responsibility) => renderTemplate(responsibilityTemplate, { responsibility }))
    .join('');
  const skillMarkup = skills.map((skill) => renderTemplate(skillTemplate, { skill })).join('');
  const projectMarkup = projects
    .map((project) => renderTemplate(projectItemTemplate, { project }))
    .join('');
  const projectSection = projectMarkup
    ? renderTemplate(projectTemplate, context.messages, projectMarkup)
    : '';

  return renderTemplate(
    itemTemplate,
    {
      ...itemValues,
      experienceResponsibilitiesLabel: context.messages.experienceResponsibilitiesLabel,
      responsibilityCount: String(responsibilities.length),
      experienceSkillsLabel: context.messages.experienceSkillsLabel,
    },
    responsibilityMarkup,
  )
    .replace('{{skills}}', skillMarkup)
    .replace('{{projectSection}}', projectSection);
}

/** Render the work history timeline from its HTML templates and sample data. */
export function renderExperience(context: LanguageRenderContext): string {
  const items = context.portfolio.experience
    .map((item) => renderExperienceItem(item, context))
    .join('');

  return renderTemplate(template, context.messages, items);
}
