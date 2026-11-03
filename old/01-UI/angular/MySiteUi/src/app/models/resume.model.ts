interface OrderByModel {
    priority: number
}

interface SkillResponse extends OrderByModel {
    id: number;
    name: string;
    precentages: number;
    resumeId: number;
}

interface EducationResponse extends OrderByModel {
    id: number;
    specializationName: string;
    schoolName: string;
    startYear: number;
    endYear: number;
    resumeId: number;
    educationDescription: string;
}

interface ExpirienceDescriptionLineResponse extends OrderByModel {
    id: number;
    line: string;
    expirienceId: number;
}

interface ExpirienceResponse extends OrderByModel {
    id: number;
    companyName: string;
    position: string;
    startDate: Date;
    endDate: Date | null;
    usedSkills: string
    resumeId: number;
    expirienceDescriptionLines: ExpirienceDescriptionLineResponse[]
}

export interface ResumeResponse {
    id: number;
    name: string
    age: number;
    residence: string;
    address: string;
    phone: string;
    email: string;
    photoPath: string;
    yearsOfExpirience: number;
    cvPath: string;
    educations: EducationResponse[];
    expiriences: ExpirienceResponse[];
    skills: SkillResponse[];
}
