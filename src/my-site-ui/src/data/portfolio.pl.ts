import type { Profile, ShowcaseItem, TimelineItem } from '../models/portfolio';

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
];

export const education: TimelineItem[] = [
  {
    period: '2007 — 2011',
    title: 'Inżynier · Technologie internetowe',
    organization: 'Collegium Da Vinci',
    description: 'Wykształcenie wyższe w obszarze technologii internetowych.',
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
