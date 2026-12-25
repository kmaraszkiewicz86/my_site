import credentialTemplate from './credential-item.html?raw';
import languageTemplate from './language-item.html?raw';
import template from './certificates.html?raw';
import type { LanguageRenderContext } from '../../models/localization';
import { renderTemplate } from '../../../../shared/services/template';

/** Render language and certificate details from their local HTML components. */
export function renderCertificates(context: LanguageRenderContext): string {
  const languageItems = context.portfolio.languages
    .map((language) => renderTemplate(languageTemplate, language))
    .join('');
  const credentialItems = context.portfolio.credentials
    .map((credential) =>
      renderTemplate(credentialTemplate, {
        ...credential,
        openCredentialLink: context.messages.openCredentialLink,
      }),
    )
    .join('');

  return renderTemplate(template, context.messages)
    .replace('{{languages}}', languageItems)
    .replace('{{credentials}}', credentialItems);
}
