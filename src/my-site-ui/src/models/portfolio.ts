export interface TimelineItem {
  period: string;
  title: string;
  organization: string;
  description?: string;
  roleTag?: string;
  responsibilities?: string[];
  skills?: string[];
  projects?: string[];
}

export interface ShowcaseItem {
  category: string;
  title: string;
  description: string;
  detail: string;
  url: string;
  linkLabel: string;
}

export interface Profile {
  name: string;
  role: string;
  location: string;
  email: string;
  linkedIn: string;
  github: string;
  summary: string;
}

export interface CredentialItem {
  name: string;
  issuer: string;
  year: string;
  url: string;
}

export interface LanguageItem {
  name: string;
  level: string;
}

export interface PortfolioData {
  profile: Profile;
  experience: TimelineItem[];
  education: TimelineItem[];
  skills: string[];
  languages: LanguageItem[];
  credentials: CredentialItem[];
  publications: ShowcaseItem[];
  videos: ShowcaseItem[];
  packages: ShowcaseItem[];
  applications: ShowcaseItem[];
}
