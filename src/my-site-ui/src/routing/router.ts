import { routes } from './routes';

/**
 * Resolve a pathname independently of the query string and fragment.
 * @param pathname The pathname supplied by the browser.
 * @returns The matching route, or undefined for unknown paths.
 */
export function getRoute(pathname: string) {
  const path = pathname.replace(/\/+$/u, '') || '/';
  return routes.get(path);
}

/**
 * Load the requested page and restore its initial fragment after lazy rendering.
 * @param container The application root.
 * @param location The current browser path and fragment.
 * @returns A promise that resolves when the page is mounted.
 */
export async function mountRoute(
  container: HTMLElement,
  location: Pick<Location, 'pathname' | 'hash'>,
): Promise<void> {
  // Select the page by path so native anchor links still work within it.
  const route = getRoute(location.pathname);
  if (!route) {
    document.title = '404 Not Found';
    container.innerHTML = '<main><h1>404 Not Found</h1></main>';
    return;
  }

  document.documentElement.dataset.feature = route.feature;
  const preloads = document.getElementById(route.feature + '-preloads');
  if (preloads instanceof HTMLTemplateElement) {
    document.head.append(preloads.content);
  }

  // Fetch this page's code and styles, then connect its controls.
  const page = await route.load();
  page.mount(container);

  if (location.hash) {
    document.getElementById(location.hash.slice(1))?.scrollIntoView({ behavior: 'instant' });
  }
}
