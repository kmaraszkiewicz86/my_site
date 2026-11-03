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
