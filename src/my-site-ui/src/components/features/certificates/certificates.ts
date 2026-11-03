import credentialTemplate from './credential-item.html?raw';
import languageTemplate from './language-item.html?raw';
import template from './certificates.html?raw';
import { credentials, languages } from '../../../data/portfolio.pl';
import { renderTemplate } from '../../../services/template';

/** Render language and certificate details from their local HTML components. */
export function renderCertificates(): string {
  const languageItems = languages
    .map((language) => renderTemplate(languageTemplate, language))
    .join('');
  const credentialItems = credentials
    .map((credential) => renderTemplate(credentialTemplate, credential))
    .join('');

  return template
    .replace('{{languages}}', languageItems)
    .replace('{{credentials}}', credentialItems);
}
