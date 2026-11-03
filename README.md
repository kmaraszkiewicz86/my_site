# Personal portfolio / Portfolio osobiste

## English

A static personal portfolio is being built in stages with Vite, TypeScript, HTML5 and CSS3. The current stage is an empty application shell; portfolio content, styling, translations and PDF generation will be added in later stages. Vitest is configured for unit tests. The previous application is documented in [`old/`](old/README.md), and the original `banner.png` remains in the repository root for later use.

### Requirements

- Node.js 22.12+, 24.x or 26+ and npm.

### Getting started

From the repository root, enter the new UI project directory:

```sh
cd src/my-site-ui
npm install
npm run dev
```

Open the local address printed by Vite. The page is intentionally empty at this stage.

### Build and tests

Run these commands from `src/my-site-ui/`:

```sh
npm run build
npm run preview
npm test
```

The production build is created in `src/my-site-ui/dist/`. The test command succeeds when no tests exist yet; meaningful tests will be added with application logic. `npm run preview` serves a previously generated build locally.

### Project structure

- `src/my-site-ui/index.html`: application entry page.
- `src/my-site-ui/src/main.ts`: TypeScript entry point.
- `src/my-site-ui/src/styles/main.css`: reserved stylesheet.
- `old/`: legacy application, excluded from the new build.

Instructions for content, translations, PDF generation and deployment to webio.pl will be added when those features are implemented.

## Polski

Statyczne portfolio powstaje etapami z użyciem Vite, TypeScript, HTML5 i CSS3. Obecny etap obejmuje pusty szablon aplikacji; treści, wygląd, tłumaczenia i generowanie PDF zostaną dodane później. Vitest jest skonfigurowany do testów jednostkowych. Poprzednia aplikacja jest opisana w [`old/`](old/README.md), a oryginalny `banner.png` pozostaje w katalogu głównym do późniejszego wykorzystania.

### Wymagania

- Node.js 22.12+, 24.x lub 26+ oraz npm.

### Uruchamianie

W katalogu głównym repozytorium przejdź do katalogu nowego interfejsu:

```sh
cd src/my-site-ui
npm install
npm run dev
```

Otwórz lokalny adres wyświetlony przez Vite. Na tym etapie strona jest celowo pusta.

### Budowanie i testy

Uruchom poniższe polecenia w katalogu `src/my-site-ui/`:

```sh
npm run build
npm run preview
npm test
```

Wersja produkcyjna powstaje w katalogu `src/my-site-ui/dist/`. Polecenie testowe kończy się poprawnie również wtedy, gdy testów jeszcze nie ma; będą dodawane wraz z logiką aplikacji. `npm run preview` uruchamia lokalny podgląd wcześniej zbudowanej wersji.

### Struktura projektu

- `src/my-site-ui/index.html` — strona wejściowa aplikacji.
- `src/my-site-ui/src/main.ts` — punkt wejścia TypeScript.
- `src/my-site-ui/src/styles/main.css` — przygotowany plik stylów.
- `old/` — stara aplikacja, wyłączona z nowego procesu budowania.

Instrukcje edycji treści, tłumaczeń, generowania PDF i wdrożenia na webio.pl zostaną dodane wraz z tymi funkcjonalnościami.
