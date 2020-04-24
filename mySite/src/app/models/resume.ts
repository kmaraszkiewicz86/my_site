export class Resume {
    yearsOfExpirience: number;
    education: Education[];
    expirience: Expirience[];
    skills: string[]
}

export class Education {
    specializationName: string;
    schoolName: string;
    startDate: number;
    endDate: number;
    descriptionLines: string[]
}

export class Expirience {
    companyName: string;
    position: string;
    startDate: Date;
    endDate: Date;
    descriptionLines: string[];
    usedSkills: string;
}