/** Escape dynamic text before inserting it into an HTML template. */
function escapeHtml(value: string): string {
  return value
    .replaceAll('&', '&amp;')
    .replaceAll('<', '&lt;')
    .replaceAll('>', '&gt;')
    .replaceAll('"', '&quot;')
    .replaceAll("'", '&#39;');
}

/** Fill a readable HTML template with text values and trusted rendered child markup. */
export function renderTemplate(template: string, values: object = {}, childMarkup = ''): string {
  const withChildren = template.replace('{{items}}', childMarkup);

  return Object.entries(values).reduce(
    (result, [key, value]) => result.replaceAll(`{{${key}}}`, escapeHtml(value)),
    withChildren,
  );
}

/**
 * Insert trusted component markup in one pass so nested text stays untouched.
 * @param layout The page layout with named placeholders.
 * @param sections The rendered HTML for each placeholder, with user text already escaped.
 * @returns The composed page markup.
 */
export function renderLayout(layout: string, sections: Readonly<Record<string, string>>): string {
  return layout.replace(
    /\{\{(\w+)\}\}/gu,
    (placeholder, key: string) => sections[key] ?? placeholder,
  );
}
