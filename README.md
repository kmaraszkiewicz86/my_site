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
npm run lint
npm test
npm run format
npm run format:check
```

The production build is created in `src/my-site-ui/dist/`. `npm run preview` serves a previously generated build locally. `npm test` runs the Vitest unit tests for language switching, saved preferences, dataset selection, HTML escaping, collapsed details and optional rendering blocks. Shared fictional data lives in `src/my-site-ui/tests/fixtures/portfolio.ts`; dataset selection tests mock both production data modules. Tests must use mocks or synthetic fixtures and must not depend on production CV datasets or compare personal CV content. `npm run format` formats the whole new UI project and the root `README.md` and `AGENTS.md`; `npm run format:check` checks the same files. Build output and installed dependencies are excluded.

### Routes and features

- [Portfolio](http://localhost:5173/) at `/` preserves section links such as `/#experience` and `/#skills`.
- [Christmas card](http://localhost:5173/greeting-cards/christmas) at `/greeting-cards/christmas` opens a Polish greeting and a photo when the gift is activated. A trailing slash is optional.

Each page is a vertical slice under `src/my-site-ui/src/features/`. The router sets `data-feature` on `<html>` and imports only the selected module and its styles. Each stylesheet uses CSS `@scope` to isolate the page. Vitest covers route matching, layout rendering and gift interactions.

### Project structure

- `src/my-site-ui/index.html`: application entry page.
- `src/my-site-ui/src/main.ts`: TypeScript entry point.
- `src/my-site-ui/src/routing/` contains the lazy route map in `routes.ts` and page selection in `router.ts`.
- `src/my-site-ui/src/features/my-site/` contains the portfolio layout and entry module.
- `src/my-site-ui/src/features/greeting-cards/` contains the card layout and theme. The `christmas/` folder holds the page, images in `assets/`, gift logic and tests.
- `src/my-site-ui/src/features/my-site/styles/main.css`: visual styles and responsive layout.
- `src/my-site-ui/src/features/my-site/components/`: each feature or section has a folder containing its TypeScript component, HTML markup and any local partial templates.
- `src/my-site-ui/src/shared/services/template.ts`: inserts data into HTML templates.
- `src/my-site-ui/src/features/my-site/data/portfolio.pl.ts` and `portfolio.en.ts`: Polish and English profile, CV and portfolio content.
- `src/my-site-ui/src/features/my-site/locales/pl.json` and `en.json`: Polish and English interface translations.
- `src/my-site-ui/src/features/my-site/services/localization.ts`: saved language preference and translation selection.
- `src/my-site-ui/src/features/my-site/services/portfolio-data.ts`: localized CV data selection.
- `src/my-site-ui/public/assets/certificates/`: downloadable certificate originals linked from the CV.
- `src/my-site-ui/public/assets/images/`: original banner and its three resized PNG copies.
- `old/`: legacy application, excluded from the new build.

Each experience entry keeps the complete duty list, role-specific skills and any named project found in the supplied portfolio HTML. Duties are collapsed by default in a native, keyboard-accessible disclosure control; the full list remains available for each role.

### Responsive banner

The banner uses HTML `<picture>`. At widths up to 480 CSS pixels, the whole image appears above the text, keeps its 3:4 proportions and has no dark overlay. On larger screens, text stays overlaid on the image. The selected files are `banner-phone.png` (720 × 960, 3:4) up to 480 pixels, `banner-tablet.png` (1280 × 960, 4:3) above 480 and below 961 pixels, and `banner-desktop.png` (1600 × 900, 16:9) from 961 pixels. These are project-specific, user-approved dimensions, not device standards.

All three files are resized directly from `src/my-site-ui/public/assets/images/banner.png`. The approved non-uniform scaling keeps the whole source frame and changes its proportions, without cropping, padding, AI generation or added background. On larger screens, CSS `object-fit: fill` also keeps the complete frame visible inside the content-sized banner; on phones, `height: auto` preserves the resized file's aspect ratio. The original stays unchanged. The HTML `media` conditions and CSS viewport ranges must stay aligned. Only the portfolio route activates the banner preload links in `index.html` before loading its page module.

To recreate the copies, run the following from `src/my-site-ui/`. Sharp CLI is a one-off image preparation tool, not an application dependency:

```sh
npx --yes --package=sharp-cli sharp -i public/assets/images/banner.png -o public/assets/images/banner-phone.png -f png --compressionLevel 9 resize 720 960 --fit fill
npx --yes --package=sharp-cli sharp -i public/assets/images/banner.png -o public/assets/images/banner-tablet.png -f png --compressionLevel 9 resize 1280 960 --fit fill
npx --yes --package=sharp-cli sharp -i public/assets/images/banner.png -o public/assets/images/banner-desktop.png -f png --compressionLevel 9 resize 1600 900 --fit fill
```

Implementation references: [MDN picture element](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Elements/picture), [MDN object-fit](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/Properties/object-fit), and [web.dev image discovery and LCP](https://web.dev/articles/optimize-lcp#optimize_when_the_resource_is_discovered).

### Updating content and languages

Edit CV entries and portfolio cards in both `src/my-site-ui/src/features/my-site/data/portfolio.pl.ts` and `portfolio.en.ts`. Keep both datasets aligned and preserve the same item order where the content represents the same record. Update interface labels in `src/my-site-ui/src/features/my-site/locales/pl.json` and `en.json`, keeping the keys identical. The language service uses the `portfolio-language` local-storage key and defaults to English.

Certificate files belong in `src/my-site-ui/public/assets/certificates/`; reference them from both language datasets with paths under `/assets/certificates/`. Clicking the CV PDF button renders the current language's CV data into the CV HTML template and generates a downloadable PDF in the browser with `html2pdf.js`; no PDF files are stored or generated during deployment.

### Static deployment

Run `npm run build` from `src/my-site-ui/`, then upload the contents of `src/my-site-ui/dist/` to the web directory configured for the portfolio domain in the webio.pl hosting panel. The domain's document root must point to the uploaded static files so that `index.html` is served at the site root. Configure an internal rewrite from `/greeting-cards/christmas` (with or without the trailing slash) to `/index.html` on webio.pl so that the address stays unchanged after a refresh.

Azure Static Web Apps uses `public/staticwebapp.config.json`, copied into `dist/` by Vite. Its navigation fallback serves `/index.html` and excludes `/assets/*`. The Azure workflow runs `npm run lint` and `npm test` before deployment.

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
npm run lint
npm test
npm run format
npm run format:check
```

Wersja produkcyjna powstaje w katalogu `src/my-site-ui/dist/`. `npm run preview` uruchamia lokalny podgląd wcześniej zbudowanej wersji. `npm test` uruchamia testy Vitest sprawdzające przełączanie języka, zapamiętywanie wyboru, dobór zbioru danych, kodowanie znaków HTML, zwinięte szczegóły i warunkowe renderowanie sekcji. Wspólne fikcyjne dane znajdują się w `src/my-site-ui/tests/fixtures/portfolio.ts`; testy wyboru zbioru danych mockują oba produkcyjne moduły danych. Testy muszą korzystać z mocków lub sztucznych danych testowych i nie mogą zależeć od produkcyjnych danych CV ani porównywać osobistych treści CV. `npm run format` formatuje cały nowy projekt interfejsu oraz główne pliki `README.md` i `AGENTS.md`; `npm run format:check` sprawdza ten sam zakres. Pliki wynikowe i zainstalowane zależności są pomijane.

### Adresy i funkcjonalności

- [Portfolio](http://localhost:5173/) pod adresem `/` zachowuje odnośniki do sekcji, np. `/#experience` i `/#skills`.
- [Kartka bożonarodzeniowa](http://localhost:5173/greeting-cards/christmas) pod adresem `/greeting-cards/christmas` wyświetla po otwarciu prezentu polskie życzenia i zdjęcie. Końcowy ukośnik jest opcjonalny.

Każda funkcjonalność ma własny katalog w `src/my-site-ui/src/features/`. Router ustawia `data-feature` na elemencie `<html>` i ładuje tylko wybrany moduł wraz z jego stylami. Reguła CSS `@scope` izoluje style każdej strony. Vitest sprawdza również dopasowanie tras, składanie widoków i otwieranie prezentu.

### Struktura projektu

- `src/my-site-ui/index.html` — strona wejściowa aplikacji.
- `src/my-site-ui/src/main.ts` — punkt wejścia TypeScript.
- `src/my-site-ui/src/routing/` zawiera rejestr tras w `routes.ts` i wybór strony w `router.ts`.
- `src/my-site-ui/src/features/my-site/` zawiera układ i moduł startowy portfolio.
- `src/my-site-ui/src/features/greeting-cards/` zawiera układ i style kartek. W `christmas/` znajdują się widok, obrazy w `assets/`, logika prezentu i testy.
- `src/my-site-ui/src/features/my-site/styles/main.css` — style i układ responsywny.
- `src/my-site-ui/src/features/my-site/components/` — każda funkcja lub sekcja ma własny folder z komponentem TypeScript, plikiem HTML i lokalnymi fragmentami szablonu.
- `src/my-site-ui/src/shared/services/template.ts` — wstawianie danych do szablonów HTML.
- `src/my-site-ui/src/features/my-site/data/portfolio.pl.ts` i `portfolio.en.ts` — polskie i angielskie dane profilu, CV i portfolio.
- `src/my-site-ui/src/features/my-site/locales/pl.json` i `en.json` — tłumaczenia polskiego i angielskiego interfejsu.
- `src/my-site-ui/src/features/my-site/services/localization.ts` — zapisany wybór języka i dobór tłumaczeń.
- `src/my-site-ui/src/features/my-site/services/portfolio-data.ts` — wybór językowej wersji danych CV.
- `src/my-site-ui/public/assets/certificates/` — oryginalne certyfikaty do pobrania z widoku CV.
- `src/my-site-ui/public/assets/images/` — oryginalny baner i trzy przeskalowane kopie PNG.
- `old/` — stara aplikacja, wyłączona z nowego procesu budowania.

Każdy wpis doświadczenia zawiera pełny zakres obowiązków, umiejętności przypisane do stanowiska i wymienione w dostarczonym HTML-u nazwy projektów. Obowiązki są domyślnie zwinięte w natywnym, obsługiwanym klawiaturą elemencie; pełna lista pozostaje dostępna dla każdego stanowiska.

### Responsywny baner

Baner wykorzystuje HTML `<picture>`. Do 480 pikseli CSS całe zdjęcie jest nad tekstem, zachowuje proporcje 3:4 i nie ma warstwy przyciemniającej. Na większych ekranach tekst pozostaje nałożony na obraz. Do 480 pikseli wybierany jest `banner-phone.png` (720 × 960, 3:4), powyżej 480 i poniżej 961 pikseli `banner-tablet.png` (1280 × 960, 4:3), a od 961 pikseli `banner-desktop.png` (1600 × 900, 16:9). Wymiary zostały zatwierdzone dla tego projektu i nie są standardem określającym typ urządzenia.

Wszystkie kopie powstają bezpośrednio z `src/my-site-ui/public/assets/images/banner.png`. Zatwierdzone skalowanie nieproporcjonalne zachowuje cały kadr i zmienia jego proporcje, bez kadrowania, pustych pasów, generowania AI ani dorysowywania tła. Na większych ekranach CSS `object-fit: fill` zachowuje cały kadr również podczas dopasowania do banera o wysokości wynikającej z treści; na telefonach `height: auto` zachowuje proporcje przeskalowanego pliku. Oryginał pozostaje niezmieniony. Warunki `media` w HTML i zakresy CSS muszą być zgodne. Router aktywuje linki preload w `index.html` tylko dla portfolio, przed załadowaniem jego modułu.

Polecenia odtwarzające kopie znajdują się w angielskiej sekcji „Responsive banner”; uruchamiaj je z `src/my-site-ui/`. Sharp CLI służy wyłącznie do przygotowania grafik i nie jest zależnością aplikacji.

Źródła techniczne: [MDN — picture](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Elements/picture), [MDN — object-fit](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/Properties/object-fit) oraz [web.dev — wykrywanie obrazu i LCP](https://web.dev/articles/optimize-lcp#optimize_when_the_resource_is_discovered).

### Aktualizacja treści i języków

Edytuj wpisy CV i karty portfolio w plikach `src/my-site-ui/src/features/my-site/data/portfolio.pl.ts` oraz `portfolio.en.ts`. Utrzymuj zgodność obu zbiorów i zachowuj kolejność elementów opisujących te same pozycje. Etykiety interfejsu aktualizuj w `src/my-site-ui/src/features/my-site/locales/pl.json` i `en.json`, pozostawiając identyczne klucze. Serwis językowy zapisuje wybór pod kluczem `portfolio-language` i domyślnie wybiera angielski.

Pliki certyfikatów umieszczaj w `src/my-site-ui/public/assets/certificates/`; w obu zbiorach danych wskazuj je ścieżkami zaczynającymi się od `/assets/certificates/`. Kliknięcie przycisku PDF CV renderuje dane w aktualnym języku do szablonu HTML i generuje plik w przeglądarce za pomocą `html2pdf.js`; żadne pliki CV PDF nie są przechowywane ani generowane podczas wdrożenia.

### Wdrożenie statyczne

Uruchom `npm run build` w katalogu `src/my-site-ui/`, a następnie prześlij zawartość `src/my-site-ui/dist/` do katalogu WWW skonfigurowanego dla domeny portfolio w panelu webio.pl. Katalog główny domeny musi wskazywać na przesłane pliki statyczne, tak aby `index.html` był dostępny pod adresem głównym. Na webio.pl skonfiguruj wewnętrzne przepisanie ścieżki `/greeting-cards/christmas` z końcowym ukośnikiem i bez niego na `/index.html`, aby odświeżenie kartki zachowało jej adres.

Azure Static Web Apps używa pliku `public/staticwebapp.config.json`, który Vite kopiuje do `dist/`. Reguła `navigationFallback` zwraca `/index.html` z wyłączeniem `/assets/*`. Workflow Azure uruchamia `npm run lint` i `npm test` przed wdrożeniem.
