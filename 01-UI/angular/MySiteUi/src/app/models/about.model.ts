export interface PersonalDataDescriptionLines {
  id: number;
  priority: number;
  line: string;
  personalDataId: number
}

export interface About {
  name: string;
  personalDataDescriptionLines: PersonalDataDescriptionLines[];
  photoPath: string;
}
