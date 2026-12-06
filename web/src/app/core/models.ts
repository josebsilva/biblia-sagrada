export interface Translation {
  id: string;
  name: string;
  abbreviation: string;
  license: string;
  attribution: string;
  url: string | null;
  hasText: boolean;
}

export interface DatingOption {
  chronology: string;
  label: string;
  basis: string;
}

export interface Source {
  title: string;
  detail: string | null;
  url: string | null;
}

export interface Finding {
  title: string;
  summary: string;
  sources: Source[];
}

export interface StudyEvent {
  id: string;
  order: number;
  period: string;
  title: string;
  reference: string;
  summary: string;
  detail: string;
  dating: DatingOption[];
  people: string[];
  places: string[];
  crossReferences: string[];
  curiosities: string[];
}

export interface Person {
  id: string;
  name: string;
  meaning: string | null;
  father: string | null;
  mother: string | null;
  spouses: string[];
  ageAtDeath: number | null;
  references: string[];
  summary: string;
}

export interface Place {
  id: string;
  name: string;
  modernName: string | null;
  latitude: number | null;
  longitude: number | null;
  certainty: string;
  references: string[];
  summary: string;
  findings: Finding[];
}

export interface BookStudy {
  book: string;
  name: string;
  events: StudyEvent[];
  people: Person[];
  places: Place[];
}
