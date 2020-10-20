export class Resume {
    yearsOfExpirience: number;
    cvPath: string;
    education: Education[];
    expirience: Expirience[];
    skills: Skill[]
}

export class Education {
    specializationName: string;
    schoolName: string;
    startYear: number;
    endYear: number;
    educationDescriptionLines: EducationDescriptionLines[]
}

export class Expirience {
    companyName: string;
    position: string;
    startDate: Date;
    endDate: Date;
    expirienceDescriptionLines: ExpirienceDescriptionLines[];
    usedSkills: string;
}

export class Skill {
    name: string
}

export class ExpirienceDescriptionLines {
    line: string;
}

export class EducationDescriptionLines {
    line: string
}
