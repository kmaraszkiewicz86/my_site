import './styles/main.css';
import type { LanguageRenderContext } from './models/localization';
import { getCurrentLocale, getLocaleMessages, toggleCurrentLocale } from './services/localization';
import { getPortfolioData } from './services/portfolio-data';
import { renderHeader } from './components/features/header/header';
import { renderIntroBanner } from './components/features/intro-banner/intro-banner';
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

if (app) {
  renderApplication();
  app.addEventListener('click', handleLanguageToggle);
}
