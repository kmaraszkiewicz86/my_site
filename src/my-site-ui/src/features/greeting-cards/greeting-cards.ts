import { renderLayout } from '../../shared/services/template';
import layout from './greeting-cards.html?raw';
import './greeting-cards.css';

/**
 * Render a Polish greeting card with the original page header and theme.
 * @param container The application root.
 * @param card The trusted HTML template for the selected occasion.
 */
export function renderGreetingCard(container: HTMLElement, card: string): void {
  document.documentElement.lang = 'pl';
  document.querySelector('meta[name="description"]')?.remove();

  const theme = document.createElement('meta');
  theme.name = 'theme-color';
  theme.content = '#f6efe2';
  document.head.append(theme);

  // Place the occasion's markup inside the shared greeting card layout.
  container.innerHTML = renderLayout(layout, { card });
}
