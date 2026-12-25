import template from './cv-document.html?raw';
import experienceTemplate from './cv-experience-item.html?raw';
import educationTemplate from './cv-education-item.html?raw';
import listItemTemplate from './cv-list-item.html?raw';
import projectsTemplate from './cv-projects.html?raw';
import type { LanguageRenderContext } from '../../models/localization';
import { renderTemplate } from '../../../../shared/services/template';

/** Render a print-friendly CV document using the selected locale's portfolio data. */
export function renderCvDocument(context: LanguageRenderContext): string {
  const experienceItems = context.portfolio.experience
    .map((item) => {
      const responsibilities = (item.responsibilities ?? [])
        .map((value) => renderTemplate(listItemTemplate, { value }))
        .join('');
      const skills = (item.skills ?? []).join(', ');
      const projects = (item.projects ?? []).join(', ');
      const projectBlock = projects
        ? renderTemplate(projectsTemplate, {
            experienceProjectsLabel: context.messages.experienceProjectsLabel,
            projects,
          })
        : '';

      return renderTemplate(experienceTemplate, {
        period: item.period,
        title: item.title,
        organization: item.organization,
        roleTag: item.roleTag ?? '',
        description: item.description ?? '',
        experienceSkillsLabel: context.messages.experienceSkillsLabel,
        skills,
      })
        .replace('{{projectBlock}}', projectBlock)
        .replace('{{responsibilities}}', responsibilities);
    })
    .join('');
  const educationItems = context.portfolio.education
    .map((item) => renderTemplate(educationTemplate, item))
    .join('');
  const skillItems = context.portfolio.skills
    .map((value) => renderTemplate(listItemTemplate, { value }))
    .join('');
  const languageItems = context.portfolio.languages
    .map((item) => renderTemplate(listItemTemplate, { value: `${item.name} — ${item.level}` }))
    .join('');
  const credentialItems = context.portfolio.credentials
    .map((item) =>
      renderTemplate(listItemTemplate, { value: `${item.name} — ${item.issuer} ${item.year}` }),
    )
    .join('');
  const profile = context.portfolio.profile;

  return renderTemplate(template, {
    ...context.messages,
    ...profile,
  })
    .replace('{{experienceItems}}', experienceItems)
    .replace('{{educationItems}}', educationItems)
    .replace('{{skillItems}}', skillItems)
    .replace('{{languageItems}}', languageItems)
    .replace('{{credentialItems}}', credentialItems);
}
