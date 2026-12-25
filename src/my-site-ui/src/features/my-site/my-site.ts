import layout from './my-site.html?raw';
import { renderLayout } from '../../shared/services/template';
import './styles/main.css';
import './styles/cv.css';
import type { LanguageRenderContext } from './models/localization';
import { getCurrentLocale, getLocaleMessages, toggleCurrentLocale } from './services/localization';
import { getPortfolioData } from './services/portfolio-data';
import { renderHeader } from './components/header/header';
import { renderIntroBanner } from './components/intro-banner/intro-banner';
import { renderCvDocument } from './components/cv-document/cv-document';
import { renderAbout } from './components/about/about';
import { renderExperience } from './components/experience/experience';
import { renderEducation } from './components/education/education';
import { renderSkills } from './components/skills/skills';
import { renderCertificates } from './components/certificates/certificates';
import { renderPublications } from './components/publications/publications';
import { renderVideos } from './components/videos/videos';
import { renderPackages } from './components/packages/packages';
import { renderApplications } from './components/applications/applications';
import { renderContact } from './components/contact/contact';
import { renderFooter } from './components/footer/footer';

/**
 * Create the localized content context used by every page section.
 * @returns The active language, translated labels and portfolio data.
 */
function createLanguageRenderContext(): LanguageRenderContext {
  const locale = getCurrentLocale();

  return {
    locale,
    messages: getLocaleMessages(locale),
    portfolio: getPortfolioData(locale),
  };
}

/**
 * Render all portfolio sections and synchronize document metadata.
 * @param container The application root for the portfolio.
 */
function renderPortfolio(container: HTMLElement): void {
  // Use one language selection for the screen and the downloadable CV.
  const context = createLanguageRenderContext();
  const description = document.querySelector<HTMLMetaElement>('meta[name="description"]');

  // Assemble the layout from already rendered section templates.
  container.innerHTML = renderLayout(layout, {
    header: renderHeader(context),
    introBanner: renderIntroBanner(context),
    about: renderAbout(context),
    experience: renderExperience(context),
    education: renderEducation(context),
    skills: renderSkills(context),
    certificates: renderCertificates(context),
    publications: renderPublications(context),
    videos: renderVideos(context),
    packages: renderPackages(context),
    applications: renderApplications(context),
    contact: renderContact(context),
    footer: renderFooter(context),
    cvDocument: renderCvDocument(context),
  });

  document.documentElement.lang = context.locale;
  document.title = context.messages.documentTitle;
  if (description) {
    description.content = context.messages.metaDescription;
  }
}

/**
 * Switch the portfolio language from the header control.
 * @param event The click delegated by the portfolio container.
 */
function handleLanguageToggle(event: MouseEvent): void {
  if (
    !(event.currentTarget instanceof HTMLElement) ||
    !(event.target instanceof Element) ||
    !event.target.closest('[data-language-toggle]')
  ) {
    return;
  }

  toggleCurrentLocale();
  // Refresh the localized content without registering event handlers again.
  renderPortfolio(event.currentTarget);
}

/**
 * Generate and download a PDF of the CV in the current language.
 * @param event The click delegated by the portfolio container.
 * @returns A promise that resolves after the download or error notification.
 */
async function handleCvDownload(event: MouseEvent): Promise<void> {
  const container = event.currentTarget;
  if (!(container instanceof HTMLElement) || !(event.target instanceof Element)) {
    return;
  }

  const button = event.target.closest<HTMLButtonElement>('[data-cv-download]');
  if (!button) {
    return;
  }

  const source = container.querySelector<HTMLElement>('.cv-pdf-source .cv-document');
  const status = container.querySelector<HTMLElement>('[data-cv-download-status]');
  if (!source) {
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

/**
 * Mount the bilingual portfolio and connect its controls.
 * @param container The application root for the portfolio.
 */
export function mount(container: HTMLElement): void {
  // Render the saved language before connecting the header and CV actions.
  renderPortfolio(container);
  container.addEventListener('click', handleLanguageToggle);
  container.addEventListener('click', handleCvDownload);
}
