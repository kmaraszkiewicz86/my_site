# Personal portfolio / Portfolio osobiste

## English

A static bilingual personal CV and portfolio built with Vite, TypeScript, HTML5 and CSS3. Polish and English versions present Krzysztof Maraszkiewicz's professional profile, work history, education, skills, certificates, courses, articles, archived YouTube videos, NuGet packages and .NET MAUI projects. The language switch saves the selected locale in `localStorage` and defaults to English. Vitest is used for unit tests. The previous application is documented in [`old/`](old/README.md), and the original `banner.png` remains in the repository root.

### Requirements

- Node.js 22.12+, 24.x or 26+ and npm.

### Getting started

From the repository root, enter the new UI project directory:

```sh
cd src/my-site-ui
npm install
npm run dev
```

Open the local address printed by Vite. The page starts in English unless a Polish preference was previously saved; use the language control in the header to switch languages.

### Build and tests

Run these commands from `src/my-site-ui/`:

```sh
npm run build
npm run preview
npm test
npm run format
npm run format:check
```

The production build is created in `src/my-site-ui/dist/`. `npm run preview` serves a previously generated build locally. `npm test` runs the Vitest unit tests for language switching, saved preferences, dataset selection, HTML escaping, collapsed details and optional rendering blocks. Shared fictional data lives in `src/my-site-ui/tests/fixtures/portfolio.ts`; dataset selection tests mock both production data modules. Tests must use mocks or synthetic fixtures and must not depend on production CV datasets or compare personal CV content. `npm run format` formats the whole new UI project and the root `README.md` and `AGENTS.md`; `npm run format:check` checks the same files. Build output and installed dependencies are excluded.

### Project structure

- `src/my-site-ui/index.html`: application entry page.
- `src/my-site-ui/src/main.ts`: TypeScript entry point.
- `src/my-site-ui/src/styles/main.css`: visual styles and responsive layout.
- `src/my-site-ui/src/components/features/`: each feature or section has a folder containing its TypeScript component, HTML markup and any local partial templates.
- `src/my-site-ui/src/services/template.ts`: inserts data into HTML templates.
- `src/my-site-ui/src/data/portfolio.pl.ts` and `portfolio.en.ts`: Polish and English profile, CV and portfolio content.
- `src/my-site-ui/src/locales/pl.json` and `en.json`: Polish and English interface translations.
- `src/my-site-ui/src/services/localization.ts`: saved language preference and translation selection.
- `src/my-site-ui/src/services/portfolio-data.ts`: localized CV data selection.
- `src/my-site-ui/public/assets/certificates/`: downloadable certificate originals linked from the CV.
- `src/my-site-ui/public/assets/images/`: copied banner asset.
- `old/`: legacy application, excluded from the new build.

Each experience entry keeps the complete duty list, role-specific skills and any named project found in the supplied portfolio HTML. Duties are collapsed by default in a native, keyboard-accessible disclosure control; the full list remains available for each role.

### Updating content and languages

Edit CV entries and portfolio cards in both `src/my-site-ui/src/data/portfolio.pl.ts` and `portfolio.en.ts`. Keep both datasets aligned and preserve the same item order where the content represents the same record. Update interface labels in `src/my-site-ui/src/locales/pl.json` and `en.json`, keeping the keys identical. The language service uses the `portfolio-language` local-storage key and defaults to English.

Certificate files belong in `src/my-site-ui/public/assets/certificates/`; reference them from both language datasets with paths under `/assets/certificates/`. Clicking the CV PDF button renders the current language's CV data into the CV HTML template and generates a downloadable PDF in the browser with `html2pdf.js`; no PDF files are stored or generated during deployment. The Azure workflow runs `npm test` before its normal build and deploy action.

### Static deployment

Run `npm run build` from `src/my-site-ui/`, then upload the contents of `src/my-site-ui/dist/` to the web directory configured for the portfolio domain in the webio.pl hosting panel. The domain's document root must point to the uploaded static files so that `index.html` is served at the site root. The Azure Static Web Apps GitHub Actions workflow installs dependencies and runs `npm test` from `src/my-site-ui/` before the deploy action; a failed test stops the job before deployment. No server-side runtime or database is required.

## Polski

Statyczna, dwujęzyczna wizytówka i portfolio CV zbudowane z użyciem Vite, TypeScript, HTML5 i CSS3. Wersje polska i angielska przedstawiają profil zawodowy Krzysztofa Maraszkiewicza, doświadczenie, edukację, umiejętności, certyfikaty, kursy, artykuły, archiwalne materiały YouTube, pakiety NuGet i aplikacje .NET MAUI. Przełącznik języka zapisuje wybór w `localStorage`; domyślnie używany jest angielski. Testy jednostkowe są uruchamiane przez Vitest. Poprzednia aplikacja jest opisana w [`old/`](old/README.md), a oryginalny `banner.png` pozostaje w katalogu głównym.

### Wymagania

- Node.js 22.12+, 24.x lub 26+ oraz npm.

### Uruchamianie

W katalogu głównym repozytorium przejdź do katalogu nowego interfejsu:

```sh
cd src/my-site-ui
npm install
npm run dev
```

Otwórz lokalny adres wyświetlony przez Vite. Strona uruchamia się po angielsku, chyba że wcześniej w przeglądarce zapisano wybór języka polskiego. Użyj przełącznika w nagłówku, aby zmienić język.

### Budowanie i testy

Uruchom poniższe polecenia w katalogu `src/my-site-ui/`:

```sh
npm run build
npm run preview
npm test
npm run format
npm run format:check
```

Wersja produkcyjna powstaje w katalogu `src/my-site-ui/dist/`. `npm run preview` uruchamia lokalny podgląd wcześniej zbudowanej wersji. `npm test` uruchamia testy Vitest sprawdzające przełączanie języka, zapamiętywanie wyboru, dobór zbioru danych, kodowanie znaków HTML, zwinięte szczegóły i warunkowe renderowanie sekcji. Wspólne fikcyjne dane znajdują się w `src/my-site-ui/tests/fixtures/portfolio.ts`; testy wyboru zbioru danych mockują oba produkcyjne moduły danych. Testy muszą korzystać z mocków lub sztucznych danych testowych i nie mogą zależeć od produkcyjnych danych CV ani porównywać osobistych treści CV. `npm run format` formatuje cały nowy projekt interfejsu oraz główne pliki `README.md` i `AGENTS.md`; `npm run format:check` sprawdza ten sam zakres. Pliki wynikowe i zainstalowane zależności są pomijane.

### Struktura projektu

- `src/my-site-ui/index.html` — strona wejściowa aplikacji.
- `src/my-site-ui/src/main.ts` — punkt wejścia TypeScript.
- `src/my-site-ui/src/styles/main.css` — style i układ responsywny.
- `src/my-site-ui/src/components/features/` — każda funkcja lub sekcja ma własny folder z komponentem TypeScript, plikiem HTML i lokalnymi fragmentami szablonu.
- `src/my-site-ui/src/services/template.ts` — wstawianie danych do szablonów HTML.
- `src/my-site-ui/src/data/portfolio.pl.ts` i `portfolio.en.ts` — polskie i angielskie dane profilu, CV i portfolio.
- `src/my-site-ui/src/locales/pl.json` i `en.json` — tłumaczenia polskiego i angielskiego interfejsu.
- `src/my-site-ui/src/services/localization.ts` — zapisany wybór języka i dobór tłumaczeń.
- `src/my-site-ui/src/services/portfolio-data.ts` — wybór językowej wersji danych CV.
- `src/my-site-ui/public/assets/certificates/` — oryginalne certyfikaty do pobrania z widoku CV.
- `src/my-site-ui/public/assets/images/` — kopia bannera.
- `old/` — stara aplikacja, wyłączona z nowego procesu budowania.

Każdy wpis doświadczenia zawiera pełny zakres obowiązków, umiejętności przypisane do stanowiska i wymienione w dostarczonym HTML-u nazwy projektów. Obowiązki są domyślnie zwinięte w natywnym, obsługiwanym klawiaturą elemencie; pełna lista pozostaje dostępna dla każdego stanowiska.

### Aktualizacja treści i języków

Edytuj wpisy CV i karty portfolio w plikach `src/my-site-ui/src/data/portfolio.pl.ts` oraz `portfolio.en.ts`. Utrzymuj zgodność obu zbiorów i zachowuj kolejność elementów opisujących te same pozycje. Etykiety interfejsu aktualizuj w `src/my-site-ui/src/locales/pl.json` i `en.json`, pozostawiając identyczne klucze. Serwis językowy zapisuje wybór pod kluczem `portfolio-language` i domyślnie wybiera angielski.

Pliki certyfikatów umieszczaj w `src/my-site-ui/public/assets/certificates/`; w obu zbiorach danych wskazuj je ścieżkami zaczynającymi się od `/assets/certificates/`. Kliknięcie przycisku PDF CV renderuje dane w aktualnym języku do szablonu HTML i generuje plik w przeglądarce za pomocą `html2pdf.js`; żadne pliki CV PDF nie są przechowywane ani generowane podczas wdrożenia. Workflow Azure uruchamia `npm test` przed standardowym buildem i deployem.

### Wdrożenie statyczne

Uruchom `npm run build` w katalogu `src/my-site-ui/`, a następnie prześlij zawartość `src/my-site-ui/dist/` do katalogu WWW skonfigurowanego dla domeny portfolio w panelu webio.pl. Katalog główny domeny musi wskazywać na przesłane pliki statyczne, tak aby `index.html` był dostępny pod adresem głównym. Workflow GitHub Actions dla Azure Static Web Apps instaluje zależności i uruchamia `npm test` w `src/my-site-ui/` przed krokiem wdrożenia; niepowodzenie testów zatrzymuje job przed deployem. Nie jest wymagany serwer aplikacyjny ani baza danych.
