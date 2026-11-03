# Personal portfolio / Portfolio osobiste

## English

A static personal CV and portfolio is being built with Vite, TypeScript, HTML5 and CSS3. The current Polish version presents Krzysztof Maraszkiewicz's professional profile, work history, education, skills, English language proficiency, certificates, courses, articles, archived YouTube videos, NuGet packages and .NET MAUI projects. English translations and PDF generation are planned for later stages. Vitest is configured for unit tests. The previous application is documented in [`old/`](old/README.md), and the original `banner.png` remains in the repository root.

### Requirements

- Node.js 22.12+, 24.x or 26+ and npm.

### Getting started

From the repository root, enter the new UI project directory:

```sh
cd src/my-site-ui
npm install
npm run dev
```

Open the local address printed by Vite. The page currently displays a visual prototype with illustrative data.

### Build and tests

Run these commands from `src/my-site-ui/`:

```sh
npm run build
npm run preview
npm test
npm run format
npm run format:check
```

The production build is created in `src/my-site-ui/dist/`. The test command succeeds when no tests exist yet; meaningful tests will be added with application logic. `npm run preview` serves a previously generated build locally. `npm run format` formats the whole new UI project and the root `README.md` and `AGENTS.md`; `npm run format:check` checks the same files. Build output and installed dependencies are excluded.

### Project structure

- `src/my-site-ui/index.html`: application entry page.
- `src/my-site-ui/src/main.ts`: TypeScript entry point.
- `src/my-site-ui/src/styles/main.css`: visual styles and responsive layout.
- `src/my-site-ui/src/components/features/`: each feature or section has a folder containing its TypeScript component, HTML markup and any local partial templates.
- `src/my-site-ui/src/services/template.ts`: inserts data into HTML templates.
- `src/my-site-ui/src/data/portfolio.pl.ts`: Polish profile and portfolio content.
- `src/my-site-ui/public/assets/certificates/`: downloadable certificate originals linked from the CV.
- `src/my-site-ui/public/assets/images/`: copied banner asset.
- `old/`: legacy application, excluded from the new build.

Instructions for content, translations, PDF generation and deployment to webio.pl will be added when those features are implemented.

## Polski

Statyczna wizytówka i portfolio CV powstaje z użyciem Vite, TypeScript, HTML5 i CSS3. Polska wersja przedstawia profil zawodowy Krzysztofa Maraszkiewicza, doświadczenie, edukację, umiejętności, znajomość angielskiego, certyfikaty, kursy, artykuły, archiwalne materiały YouTube, pakiety NuGet i aplikacje .NET MAUI. Tłumaczenie angielskie i generowanie PDF są zaplanowane na późniejsze etapy. Vitest jest skonfigurowany do testów jednostkowych. Poprzednia aplikacja jest opisana w [`old/`](old/README.md), a oryginalny `banner.png` pozostaje w katalogu głównym.

### Wymagania

- Node.js 22.12+, 24.x lub 26+ oraz npm.

### Uruchamianie

W katalogu głównym repozytorium przejdź do katalogu nowego interfejsu:

```sh
cd src/my-site-ui
npm install
npm run dev
```

Otwórz lokalny adres wyświetlony przez Vite. Na tym etapie strona pokazuje prototyp wizualny z przykładowymi danymi.

### Budowanie i testy

Uruchom poniższe polecenia w katalogu `src/my-site-ui/`:

```sh
npm run build
npm run preview
npm test
npm run format
npm run format:check
```

Wersja produkcyjna powstaje w katalogu `src/my-site-ui/dist/`. Polecenie testowe kończy się poprawnie również wtedy, gdy testów jeszcze nie ma; będą dodawane wraz z logiką aplikacji. `npm run preview` uruchamia lokalny podgląd wcześniej zbudowanej wersji. `npm run format` formatuje cały nowy projekt interfejsu oraz główne pliki `README.md` i `AGENTS.md`; `npm run format:check` sprawdza ten sam zakres. Pliki wynikowe i zainstalowane zależności są pomijane.

### Struktura projektu

- `src/my-site-ui/index.html` — strona wejściowa aplikacji.
- `src/my-site-ui/src/main.ts` — punkt wejścia TypeScript.
- `src/my-site-ui/src/styles/main.css` — style i układ responsywny.
- `src/my-site-ui/src/components/features/` — każda funkcja lub sekcja ma własny folder z komponentem TypeScript, plikiem HTML i lokalnymi fragmentami szablonu.
- `src/my-site-ui/src/services/template.ts` — wstawianie danych do szablonów HTML.
- `src/my-site-ui/src/data/portfolio.pl.ts` — polski profil i treści portfolio.
- `src/my-site-ui/public/assets/certificates/` — oryginalne certyfikaty do pobrania z widoku CV.
- `src/my-site-ui/public/assets/images/` — kopia bannera.
- `old/` — stara aplikacja, wyłączona z nowego procesu budowania.

Instrukcje edycji treści, tłumaczeń, generowania PDF i wdrożenia na webio.pl zostaną dodane wraz z tymi funkcjonalnościami.
