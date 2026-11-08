# Project guidelines

## Goal and architecture

Build a maintainable, responsive bilingual personal portfolio as a static website with Vite, TypeScript, HTML5 and CSS3. Deploy the generated `dist` files to webio.pl. Do not introduce Angular, React, a backend, a database or unnecessary dependencies.

## Structure and data

The new Vite project lives in `src/my-site-ui/`; paths such as `src`, `public` and `dist` below are relative to that project directory. Keep application logic, presentation and content separate. Use strongly typed local TypeScript data and interfaces for CV, publications, NuGet packages and applications. Maintain separate Polish and English CV data. Place reusable UI components, services, models and styles in appropriately named `src` directories; place static assets in `public`, including the supplied banner without modifying its original, and downloadable CV PDFs in `public/cv`. Keep UI translations in `src/locales/pl.json` and `src/locales/en.json`; implement language switching without a translation framework and persist the choice in localStorage. Adapt this structure only when simplicity justifies it.

## Implementation standards

Write code, identifiers, comments and documentation in English. Document every class, method and function with English JSDoc describing its purpose, significant parameters and return value where applicable. Use clear, strongly typed TypeScript and avoid needless abstractions, patterns and libraries. Provide responsive layouts, accessibility, basic SEO and optimized images. Support Polish and English PDF CV downloads and a maintainable HTML-to-PDF generation process when appropriate.

All implementation-facing names must remain English, including HTML `id` and `class` values, anchor fragments, CSS selectors, `data-*` attributes, TypeScript identifiers and test names. User-facing Polish or English copy belongs in localized content and translation files, not in implementation identifiers.

## Tests and documentation

Test application behavior using synthetic fixtures or mocks. Do not import production CV datasets into tests or assert personal CV content, wording, dates or record counts.

Use Vitest for meaningful unit tests of conditional logic, language selection, CV data selection, link generation, mappings and important helpers. Use Arrange / Act / Assert, English test descriptions and JSDoc describing the purpose of tested functions. Do not test static declarations or interfaces without logic. Update README.md whenever functionality or project structure changes; maintain Polish and English instructions covering setup, development, builds, tests, content, translations, PDF generation and deployment.

## Existing project and migration

Inspect and document existing data sources before migration. Do not invent missing content. Preserve the original banner. Until the user approves an implementation plan, limit changes to creating or updating this AGENTS.md; do not implement the site, migrate data or modify other existing files.

## Legacy migration findings

The legacy repository contains Angular, Blazor, Xamarin and an ASP.NET Core / SQL Server system; these are reference sources, not dependencies of the new static portfolio. Existing EF seed data and the older SQL backup differ, including personal and contact information. Compare and verify conflicting or outdated records with the user before publication; do not silently treat the backup as authoritative. Existing Polish and English content may differ in completeness or meaning and must be reviewed independently. Preserve ordering and relationships when extracting records, and exclude identity, authentication and other private database data. The two existing English PDF copies are identical; their completeness and currency require confirmation. The legacy email form requires a server and must not be carried over as a functioning backend feature.

## Component and section structure

Create each page section or reusable visual feature as a self-contained folder under `src/components/features/<feature-name>/`. Keep its TypeScript component and HTML markup together in that folder with matching names, for example `about/about.ts` and `about/about.html`. Keep feature-specific partial templates beside their owning feature. Put genuinely shared visual pieces in their own feature folders. TypeScript components should contain rendering logic and data mapping; multiline markup belongs in the adjacent `.html` file and should be imported as a raw Vite asset. Do not create a central `templates/` directory or place long HTML template strings in TypeScript.

## User decisions and scope

Ask instead of assuming, follow the user's instructions, and do not make changes on your own initiative.
