import { expect, it } from 'vitest';
import { renderLayout } from './template';

/** Verify that already rendered text cannot trigger another placeholder substitution. */
function preservesRenderedMarkup(): void {
  // Arrange
  const layout = '<main>{{first}}{{second}}</main>';
  const first = '<p>{{second}} $&amp;</p>';
  const second = '<p>Example</p>';

  // Act
  const markup = renderLayout(layout, { first, second });

  // Assert
  expect(markup).toBe('<main><p>{{second}} $&amp;</p><p>Example</p></main>');
}

it('inserts trusted sections once without rewriting their contents', preservesRenderedMarkup);
