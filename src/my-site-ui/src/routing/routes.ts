/** A page module loads its own styles and renders into the application container. */
interface PageModule {
  /**
   * Render the page and attach its controls.
   * @param container The application root for this page.
   */
  mount(container: HTMLElement): void;
}

/** A URL maps to a CSS scope and one lazy page module. */
interface Route {
  feature: string;
  /** Load the module for the selected page on demand. */
  load: () => Promise<PageModule>;
}

export const routes = new Map<string, Route>([
  [
    '/',
    {
      feature: 'my-site',
      load: () => import('../features/my-site/my-site'),
    },
  ],
  [
    '/greeting-cards/christmas',
    {
      feature: 'greeting-cards',
      load: () => import('../features/greeting-cards/christmas/christmas'),
    },
  ],
]);
