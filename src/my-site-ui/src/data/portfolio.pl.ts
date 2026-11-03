import type {
  CredentialItem,
  LanguageItem,
  Profile,
  ShowcaseItem,
  TimelineItem,
} from '../models/portfolio';

export const profile: Profile = {
  name: 'Krzysztof Maraszkiewicz',
  role: 'Software Engineer · .NET Developer',
  location: 'Polska',
  email: 'kmaraszkiewicz86@gmail.com',
  linkedIn: 'https://www.linkedin.com/in/krzysztof-maraszkiewicz-86b02a67',
  github: 'https://github.com/kmaraszkiewicz86',
  summary:
    'Programista full-stack specjalizujący się w technologiach .NET. Tworzę aplikacje i API, pracuję z Angular, Blazor oraz .NET MAUI. Mam doświadczenie w Azure, architekturze oprogramowania, automatyzacji testów i dostarczaniu rozwiązań w zespołach Agile.',
};

export const experience: TimelineItem[] = [
  {
    period: '09.2025 — obecnie',
    title: 'Software Engineer · Developer Microsoft 365',
    organization: 'Sii Polska',
    description:
      'Rozwój aplikacji i usług w .NET, Angularze i Azure. Praca z Azure AI Foundry, Azure AI Search i Document Intelligence, rozwój Azure Functions, testów oraz procesów CI/CD w Azure DevOps.',
  },
  {
    period: '02.2024 — 09.2025',
    title: '.NET Developer',
    organization: 'Rossmann Supermarkety Drogeryjne Polska',
    description:
      'Rozwój aplikacji i usług API dla systemów HR. Projektowanie interfejsów w Angularze, testy jednostkowe oraz praca z Entity Framework, SQL Server i MongoDB.',
  },
  {
    period: '03.2023 — 02.2024',
    title: '.NET Developer',
    organization: 'Software Interactive',
    description:
      'Tworzenie REST API i interfejsów w Angularze oraz Blazorze. Praca z DDD, CQRS, Entity Framework, Azure, Docker i testami automatycznymi.',
  },
  {
    period: '07.2017 — 02.2023',
    title: 'C# Programmer',
    organization: 'Cryptomage',
    description:
      'Rozwój systemów dla przemysłu, aplikacji backendowych, mobilnych i desktopowych. Praca z .NET, Xamarin Forms, MAUI, Angular, React, SQL Server i usługami Azure.',
  },
  {
    period: '03.2013 — 03.2017',
    title: '.NET Developer',
    organization: 'PayPro',
    description:
      'Rozwój aplikacji płatniczych i integracji z usługami zewnętrznymi, systemu rezerwacji biletów teatralnych oraz oprogramowania dla terminali płatniczych.',
  },
  {
    period: '03.2012 — 02.2013',
    title: 'Programmer',
    organization: 'PBSG Sp. z o.o.',
    description:
      'Tworzenie stron internetowych oraz rozwój aplikacji z wykorzystaniem C#, WCF, PHP i technologii webowych.',
  },
  {
    period: '10.2010 — 01.2012',
    title: 'Programmer',
    organization: 'Holicon',
    description: 'Rozwój aplikacji wspierających pracę konsultantów i menedżerów call center.',
  },
  {
    period: '06.2010 — 10.2010',
    title: 'Programmer',
    organization: 'Kronospan Szczecinek',
    description: 'Pierwsze doświadczenie zawodowe w programowaniu z użyciem C# i SharePoint.',
  },
];

export const education: TimelineItem[] = [
  {
    period: '2007 — 2011',
    title: 'Inżynier · Technologie internetowe',
    organization: 'Collegium Da Vinci',
    description: 'Wykształcenie wyższe w obszarze technologii internetowych.',
  },
  {
    period: '2006 — 2007',
    title: 'Grafika komputerowa',
    organization: 'Apedukacja',
    description: 'Kierunek grafika komputerowa.',
  },
];

export const skills = [
  'C#',
  '.NET / .NET Core',
  'ASP.NET Core',
  'Azure',
  'Angular',
  'Blazor',
  '.NET MAUI',
  'SQL Server',
  'Entity Framework Core',
  'CQRS / MediatR',
  'DDD',
  'Docker',
  'xUnit / NUnit',
  'Git / Azure DevOps',
  'JavaScript / TypeScript',
  'React',
  'Xamarin Forms',
  'Swift',
  'WPF / WinForms',
  'Oracle',
  'MongoDB',
  'RabbitMQ / Redis',
  'Kubernetes',
  'REST / WCF',
  'MVVM / MVC',
  'MSTest / Selenium',
  'Moq / NSubstitute',
  'CI/CD',
];

export const languages: LanguageItem[] = [{ name: 'Angielski', level: 'Zaawansowany' }];

export const credentials: CredentialItem[] = [
  {
    name: 'Przygotowanie zabezpieczeń i zgodności do obsługi Microsoft 365 Copilot',
    issuer: 'Microsoft Learn',
    year: '2026',
    url: '/assets/certificates/microsoft-365-copilot-security-and-compliance.pdf',
  },
  {
    name: 'Administracja bazami danych MongoDB',
    issuer: 'JSystems',
    year: '2024',
    url: '/assets/certificates/mongodb-database-administration.pdf',
  },
  {
    name: 'Scrum',
    issuer: 'Inprogress',
    year: '2019',
    url: '/assets/certificates/scrum-2019.png',
  },
  {
    name: 'Przygotowanie zespołu do pracy w metodyce Scrum',
    issuer: 'PARP / Ten Fingers',
    year: '2010',
    url: '/assets/certificates/scrum-team-preparation-2010.png',
  },
];

export const publications: ShowcaseItem[] = [
  {
    category: 'ARTYKUŁ TECHNICZNY',
    title: 'Tworzenie i publikowanie własnej paczki NuGet w .NET 10',
    description: 'Praktyczny artykuł o przygotowaniu i publikacji własnej biblioteki NuGet.',
    detail: 'LinkedIn · 2026',
    url: 'https://www.linkedin.com/feed/update/urn:li:ugcPost:7483557392711016448/',
    linkLabel: 'Czytaj na LinkedIn',
  },
  {
    category: 'DOKUMENTACJA PROJEKTU',
    title: 'Azure AI Foundry Chat Demo',
    description:
      'Dokumentacja projektu prezentującego czat z Azure AI Foundry oraz porównanie modeli językowych.',
    detail: 'GitHub · dokumentacja',
    url: 'https://github.com/kmaraszkiewicz86/AzureAiFoundryChatDemo/tree/main/docs',
    linkLabel: 'Zobacz dokumentację',
  },
];

export const videos: ShowcaseItem[] = [
  {
    category: 'KURS C# · XAMARIN',
    title: 'Prosta aplikacja w Xamarin Forms',
    description: 'Wprowadzenie do tworzenia aplikacji mobilnej w Xamarin Forms.',
    detail: 'YouTube · 2022',
    url: 'https://youtu.be/YtPgx2ygiHQ',
    linkLabel: 'Odtwórz materiał',
  },
  {
    category: 'KURS C# · XAMARIN',
    title: 'Rozszerzenie aplikacji mobilnej o MVVM — część 1',
    description: 'Budowanie aplikacji mobilnej z podziałem na model, widok i ViewModel.',
    detail: 'YouTube · 2022',
    url: 'https://youtu.be/rsFB1AgUF_U',
    linkLabel: 'Odtwórz materiał',
  },
  {
    category: 'KURS C# · XAMARIN',
    title: 'Rozszerzenie aplikacji mobilnej o MVVM — część 2',
    description: 'Kontynuacja kursu Xamarin Forms i wzorca MVVM.',
    detail: 'YouTube · 2022',
    url: 'https://youtu.be/-ifbHabTM6o',
    linkLabel: 'Odtwórz materiał',
  },
  {
    category: 'KURS C# · WEB API',
    title: 'Stworzenie prostego Web API',
    description: 'Podstawy tworzenia usługi Web API w .NET.',
    detail: 'YouTube · 2022',
    url: 'https://youtu.be/6gF5b-B69yw',
    linkLabel: 'Odtwórz materiał',
  },
  {
    category: 'XAMARIN · WEB API',
    title: 'Kurs Xamarin MVVM oraz Web API — HttpClient',
    description: 'Komunikacja aplikacji Xamarin Forms z usługą Web API.',
    detail: 'YouTube · 2022',
    url: 'https://youtu.be/8mUH5RpjR0U',
    linkLabel: 'Odtwórz materiał',
  },
  {
    category: 'XAMARIN · API',
    title: 'Pobieranie danych z Web API w aplikacji Xamarin',
    description: 'Odcinek kursu C# o pobieraniu danych z API w aplikacji mobilnej.',
    detail: 'YouTube · 2022',
    url: 'https://youtu.be/FdZvgP3wtpw',
    linkLabel: 'Odtwórz materiał',
  },
  {
    category: 'WEB API · .NET',
    title: 'Entity Framework, SQLite i AutoMapper w Web API .NET 6',
    description: 'Przykład użycia SQLite i AutoMapper w projekcie Web API.',
    detail: 'YouTube · 2022',
    url: 'https://youtu.be/sCwkoGUi5vo',
    linkLabel: 'Odtwórz materiał',
  },
  {
    category: 'XAMARIN · IOS',
    title: 'Xamarin Forms na macOS — baza danych w projekcie iOS',
    description: 'Konfiguracja bazy danych SQLite w projekcie Xamarin Forms dla iOS.',
    detail: 'YouTube · 2022',
    url: 'https://youtu.be/1VjSQwrXwfY',
    linkLabel: 'Odtwórz materiał',
  },
  {
    category: 'VISUAL STUDIO',
    title: 'Instalacja Visual Studio 2022 i pierwszy program',
    description: 'Konfiguracja środowiska Visual Studio i uruchomienie prostego programu.',
    detail: 'YouTube · 2022',
    url: 'https://youtu.be/yvSCAGo6Jx4',
    linkLabel: 'Odtwórz materiał',
  },
  {
    category: 'WINDOWS',
    title: 'Instalacja Hyper-V',
    description: 'Pokaz konfiguracji funkcji Hyper-V w systemie Windows.',
    detail: 'YouTube · 2022',
    url: 'https://youtu.be/NVPINzJxmVs',
    linkLabel: 'Odtwórz materiał',
  },
  {
    category: 'WINDOWS',
    title: 'Monitor zasobów w Windows 10',
    description: 'Krótki materiał o narzędziu Resource Monitor w Windows 10.',
    detail: 'YouTube · 2022',
    url: 'https://youtu.be/IMtO-qkoIHw',
    linkLabel: 'Odtwórz materiał',
  },
];

export const packages: ShowcaseItem[] = [
  {
    category: 'PAKIET NUGET',
    title: 'Kmaraszkiewicz86.Maui.Behaviors',
    description: 'Pakiet zachowań dla aplikacji .NET MAUI.',
    detail: 'Wersja 1.0.3',
    url: 'https://www.nuget.org/packages/Kmaraszkiewicz86.Maui.Behaviors',
    linkLabel: 'Otwórz NuGet',
  },
  {
    category: 'PAKIET NUGET',
    title: 'Kmaraszkiewicz86.SimpleCqrs',
    description: 'Biblioteka do pracy z podejściem CQRS w aplikacjach .NET.',
    detail: 'Wersja 0.1.4',
    url: 'https://www.nuget.org/packages/Kmaraszkiewicz86.SimpleCqrs',
    linkLabel: 'Otwórz NuGet',
  },
  {
    category: 'PAKIET NUGET',
    title: 'ServiceAutoInjector',
    description: 'Pakiet do automatycznej rejestracji usług i zależności.',
    detail: 'Wersja 1.0.1',
    url: 'https://www.nuget.org/packages/ServiceAutoInjector',
    linkLabel: 'Otwórz NuGet',
  },
];

export const applications: ShowcaseItem[] = [
  {
    category: 'APLIKACJA MOBILNA',
    title: 'Blood Pressure Diary',
    description:
      'Aplikacja do zapisywania pomiarów ciśnienia, przeglądania historii i ustawiania przypomnień. Obsługuje język polski i angielski.',
    detail: '.NET MAUI · EF Core · SQLite',
    url: 'https://github.com/kmaraszkiewicz86/BloodPressureDiary',
    linkLabel: 'Zobacz na GitHub',
  },
  {
    category: 'APLIKACJA MOBILNA',
    title: 'Rosary For Today',
    description:
      'Aplikacja pokazuje tajemnicę różańca przypadającą na dany dzień, krótką refleksję i opcjonalne przypomnienia.',
    detail: '.NET MAUI · Android / iOS',
    url: 'https://github.com/kmaraszkiewicz86/RosaryForToday',
    linkLabel: 'Zobacz na GitHub',
  },
  {
    category: 'APLIKACJA MOBILNA',
    title: 'Novena Tracker',
    description:
      'Aplikacja na Androida z tekstami nowenn, oparta na .NET MAUI, EF Core oraz podziale logiki zgodnym z DDD i CQRS.',
    detail: '.NET MAUI · EF Core · CQRS',
    url: 'https://github.com/kmaraszkiewicz86/NovenaTracker',
    linkLabel: 'Zobacz na GitHub',
  },
  {
    category: 'APLIKACJA MOBILNA',
    title: 'Lotto Number Randomizer',
    description:
      'Aplikacja analizuje historyczne losowania przez API i generuje losowe zestawy liczb.',
    detail: '.NET MAUI · CQRS · MVVM',
    url: 'https://github.com/kmaraszkiewicz86/LottoNumberRandomizer',
    linkLabel: 'Zobacz na GitHub',
  },
];
