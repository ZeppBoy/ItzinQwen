import { Component } from '@angular/core';
import { Consultation } from '../shared/models/consultation.model';

@Component({
  selector: 'app-history',
  standalone: true,
  templateUrl: './history.component.html',
  styleUrl: './history.component.scss'
})
export class HistoryComponent {
  consultations: Consultation[] = [
    // Mock data for now - will be replaced with actual service calls
    {
      consultationId: '1',
      userId: 'user1',
      question: 'Should I take the new job opportunity?',
      consultationDate: new Date(2025, 10, 15),
      primaryHexagramId: 1,
      changingLines: '2,4',
      userNotes: 'The guidance was very relevant to my situation',
      coinTossResults: 'JSON results would be here',
      primaryHexagram: {
        hexagramId: 1,
        number: 1,
        chineseName: '乾',
        pinyin: 'Qián',
        englishName: 'Ch\'ien, The Creative',
        russianName: 'Цянь, Творящее',
        binarySequence: '111111',
        judgmentEN: 'The Creative works sublime success, furthering through perseverance.',
        judgmentRU: 'Творящее приносит великий успех, преуспевает при постоянстве.',
        imageEN: 'The movement of heaven is full of power. Thus the superior man makes himself strong and untiring.',
        imageRU: 'Движение Неба полно силы. Так мудрый человек делает себя сильным и неутомимым.',
        trigramAbove: 'Heaven',
        trigramBelow: 'Heaven',
        sourceAttributionEN: 'Wilhelm/Baynes translation, iching-online.com',
        sourceAttributionRU: 'Русский перевод на основе работы Стивена Карчера, источник: 64hex.ru'
      }
    },
    {
      consultationId: '2',
      userId: 'user1',
      question: 'How should I approach the relationship?',
      consultationDate: new Date(2025, 10, 10),
      primaryHexagramId: 2,
      changingLines: '',
      userNotes: 'Very insightful, need to reflect more',
      coinTossResults: 'JSON results would be here',
      primaryHexagram: {
        hexagramId: 2,
        number: 2,
        chineseName: '坤',
        pinyin: 'Kūn',
        englishName: 'K\'un, The Receptive',
        russianName: 'Кунь, Восприимчивое',
        binarySequence: '000000',
        judgmentEN: 'The Receptive brings about sublime success, furthering through the perseverance of a mare.',
        judgmentRU: 'Восприимчивое приносит великий успех, преуспевает при постоянстве кобылы.',
        imageEN: 'The earth\'s condition is receptive devotion. Thus the superior man carries the outer world with a broad spirit.',
        imageRU: 'Состояние Земли - восприимчивое предание. Так мудрый человек несет внешний мир с широким духом.',
        trigramAbove: 'Earth',
        trigramBelow: 'Earth',
        sourceAttributionEN: 'Wilhelm/Baynes translation, iching-online.com',
        sourceAttributionRU: 'Русский перевод на основе работы Стивена Карчера, источник: 64hex.ru'
      }
    }
  ];

  getFormattedDate(date: Date): string {
    return new Date(date).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'short',
      day: 'numeric'
    });
  }
}