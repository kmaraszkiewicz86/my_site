import type { PortfolioData } from '../../src/features/my-site/models/portfolio';

/** Create fresh, fictional portfolio data for isolated behavior tests. */
export function createPortfolioFixture(): PortfolioData {
  return {
    profile: {
      name: 'Sample Developer',
      role: 'Sample Role',
      location: 'Sample Location',
      email: 'developer@example.test',
      linkedIn: 'https://example.test/network',
      github: 'https://example.test/code',
      summary: 'Sample profile description.',
    },
    experience: [
      {
        period: '2000 — 2001',
        title: 'Sample Role',
        roleTag: 'Sample Role Tag',
        organization: 'Example Company',
        description: 'Sample role description.',
        responsibilities: ['First sample task.', 'Second sample task.'],
        skills: ['Sample Skill'],
        projects: ['Sample Project'],
      },
    ],
    education: [],
    skills: [],
    languages: [],
    credentials: [],
    publications: [],
    videos: [],
    packages: [],
    applications: [],
  };
}
