import './styles/main.css';
import './styles/cv.css';
import type { LanguageRenderContext } from './models/localization';
import { getCurrentLocale, getLocaleMessages, toggleCurrentLocale } from './services/localization';
import { getPortfolioData } from './services/portfolio-data';
import { renderHeader } from './components/features/header/header';
import { renderIntroBanner } from './components/features/intro-banner/intro-banner';
import { renderCvDocument } from './components/features/cv-document/cv-document';
import { renderAbout } from './components/features/about/about';
import { renderExperience } from './components/features/experience/experience';
import { renderEducation } from './components/features/education/education';
import { renderSkills } from './components/features/skills/skills';
import { renderCertificates } from './components/features/certificates/certificates';
import { renderPublications } from './components/features/publications/publications';
import { renderVideos } from './components/features/videos/videos';
import { renderPackages } from './components/features/packages/packages';
import { renderApplications } from './components/features/applications/applications';
import { renderContact } from './components/features/contact/contact';
import { renderFooter } from './components/features/footer/footer';

const app = document.querySelector<HTMLDivElement>('#app');

/** Create the localized content context used by every page section. */
function createLanguageRenderContext(): LanguageRenderContext {
  const locale = getCurrentLocale();

  return {
    locale,
    messages: getLocaleMessages(locale),
    portfolio: getPortfolioData(locale),
  };
}

/** Render all portfolio sections and synchronize document language metadata. */
function renderApplication(): void {
  if (!app) {
    return;
  }

  const context = createLanguageRenderContext();
  const description = document.querySelector<HTMLMetaElement>('meta[name="description"]');

  app.innerHTML = [
    renderHeader(context),
    '<main id="main-content">',
    renderIntroBanner(context),
    '<div class="content">',
    renderAbout(context),
    '<div class="resume-grid">',
    renderExperience(context),
    '<div class="resume-aside">',
    renderEducation(context),
    renderSkills(context),
    renderCertificates(context),
    '</div></div>',
    renderPublications(context),
    renderVideos(context),
    renderPackages(context),
    renderApplications(context),
    renderContact(context),
    '</div></main>',
    renderFooter(context),
    `<div class="cv-pdf-source" aria-hidden="true">${renderCvDocument(context)}</div>`,
  ].join('');

  document.documentElement.lang = context.locale;
  document.title = context.messages.documentTitle;

  if (description) {
    description.content = context.messages.metaDescription;
  }
}

/** Switch the portfolio language when its header control is activated. */
function handleLanguageToggle(event: MouseEvent): void {
  if (!(event.target instanceof Element) || !event.target.closest('[data-language-toggle]')) {
    return;
  }

  toggleCurrentLocale();
  renderApplication();
}

/** Generate and download a PDF of the CV document in the active language. */
async function handleCvDownload(event: MouseEvent): Promise<void> {
  if (!(event.target instanceof Element) || !event.target.closest('[data-cv-download]')) {
    return;
  }

  const source = app?.querySelector<HTMLElement>('.cv-pdf-source .cv-document');
  const button = event.target.closest<HTMLButtonElement>('[data-cv-download]');
  const status = app?.querySelector<HTMLElement>('[data-cv-download-status]');

  if (!source || !button) {
    return;
  }

  const locale = getCurrentLocale();
  const messages = getLocaleMessages(locale);
  button.disabled = true;
  button.setAttribute('aria-busy', 'true');
  if (status) {
    status.textContent = messages.cvGeneratingLabel;
  }

  try {
    const { default: html2pdf } = await import('html2pdf.js');

    await html2pdf()
      .set({
        filename: `Krzysztof-Maraszkiewicz-CV-${locale}.pdf`,
        margin: [12, 12, 12, 12],
        image: { type: 'jpeg', quality: 0.98 },
        html2canvas: { scale: 2, useCORS: true, backgroundColor: '#ffffff' },
        jsPDF: { unit: 'mm', format: 'a4', orientation: 'portrait' },
      })
      .from(source)
      .save();
    if (status) {
      status.textContent = '';
    }
  } catch (error) {
    console.error('Unable to generate the CV PDF.', error);
    if (status) {
      status.textContent = messages.cvDownloadError;
    }
  } finally {
    button.disabled = false;
    button.removeAttribute('aria-busy');
  }
}

if (app) {
  renderApplication();
  app.addEventListener('click', handleLanguageToggle);
  app.addEventListener('click', (event) => void handleCvDownload(event));
}
