import { Hexagram } from './hexagram.model';

export interface Consultation {
  consultationId: string;
  userId: string;
  question?: string;
  consultationDate: Date;
  primaryHexagramId: number;
  relatingHexagramId?: number;
  changingLines: string;
  userNotes?: string;
  coinTossResults: string;
  // Properties that will be available after the consultation is retrieved
  primaryHexagram?: Hexagram;
  relatingHexagram?: Hexagram | null;
}