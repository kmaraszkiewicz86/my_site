import { mountRoute } from './routing/router';

const app = document.querySelector<HTMLElement>('#app');

if (app) {
  // Load only the feature requested by the browser.
  await mountRoute(app, window.location);
}
