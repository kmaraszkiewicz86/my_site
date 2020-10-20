export class PersonalData {
    mainRoles: string[];
    mainDescription: string;
    descriptionParagraphs: string[];
    photoPath: string;
    cvPath: string;
    age: number;
    residance: string;
    addres: string;
    email: string;
    phone: string;
    gitHub: string;
    linkedIn: string;
    serviceModels: ServiceModel[];
}

export class ServiceModel {
    title: string;
    description: string;
    iconName: string;
}