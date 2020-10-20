export class PersonalData {
    mainDescription: string;
    photoPath: string;
    age: number;
    residance: string;
    addres: string;
    email: string;
    phone: string;
    gitHub: string;
    linkedIn: string;
    services: Service[];
    mainRoles: MainRole[];
    personalDataDescriptionLines: PersonalDataDescriptionLine[];
}

export class Service {
    title: string;
    description: string;
    iconName: string;
}

export class MainRole {
    name: string;
}

export class PersonalDataDescriptionLine {
    line: string;
}
