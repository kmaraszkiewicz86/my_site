import './styles/main.css';
import { renderHeader } from './components/features/header/header';
import { renderIntroBanner } from './components/features/intro-banner/intro-banner';
import { renderAbout } from './components/features/about/about';
import { renderExperience } from './components/features/experience/experience';
import { renderEducation } from './components/features/education/education';
import { renderSkills } from './components/features/skills/skills';
import { renderPublications } from './components/features/publications/publications';
import { renderPackages } from './components/features/packages/packages';
import { renderApplications } from './components/features/applications/applications';
import { renderContact } from './components/features/contact/contact';
import { renderFooter } from './components/features/footer/footer';

const app = document.querySelector<HTMLDivElement>('#app');

if (app) {
  app.innerHTML = [
    renderHeader(),
    '<main id="main-content">',
    renderIntroBanner(),
    '<div class="content">',
    renderAbout(),
    '<div class="resume-grid">',
    renderExperience(),
    '<div class="resume-aside">',
    renderEducation(),
    renderSkills(),
    '</div></div>',
    renderPublications(),
    renderPackages(),
    renderApplications(),
    renderContact(),
    '</div></main>',
    renderFooter(),
  ].join('');
}
