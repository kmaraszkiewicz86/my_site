export interface TimelineItem {
  period: string;
  title: string;
  organization: string;
  description: string;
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
