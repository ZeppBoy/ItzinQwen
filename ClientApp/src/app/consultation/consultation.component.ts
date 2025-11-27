import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { ConsultationService } from '../services/consultation.service';

@Component({
  selector: 'app-consultation',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './consultation.component.html',
  styleUrl: './consultation.component.scss'
})
export class ConsultationComponent {
  questionForm: FormGroup;
  consultationInProgress = false;
  currentToss = 0;
  maxTosses = 6;
  tossResults: number[] = [];
  coinTosses: { heads: boolean, value: number }[][] = [];

  constructor(
    private fb: FormBuilder,
    private consultationService: ConsultationService,
    private router: Router
  ) {
    this.questionForm = this.fb.group({
      question: ['']
    });
  }

  startConsultation(): void {
    if (this.questionForm.valid) {
      this.consultationInProgress = true;
      this.currentToss = 0;
      this.tossResults = [];
      this.coinTosses = [];
    }
  }

  performToss(): void {
    if (this.currentToss < this.maxTosses) {
      // Simulate three coin tosses (0 = tails, 1 = heads)
      const coin1 = Math.random() > 0.5 ? 1 : 0;
      const coin2 = Math.random() > 0.5 ? 1 : 0;
      const coin3 = Math.random() > 0.5 ? 1 : 0;

      const coins = [
        { heads: coin1 === 1, value: coin1 },
        { heads: coin2 === 1, value: coin2 },
        { heads: coin3 === 1, value: coin3 }
      ];

      // Calculate line value (0 for 3 tails, 1 for 2T1H, 2 for 2H1T, 3 for 3H)
      const headsCount = coin1 + coin2 + coin3;
      let lineValue = 0;
      if (headsCount === 3) lineValue = 3;  // Changing Yang
      else if (headsCount === 2) lineValue = 2;  // Static Yin
      else if (headsCount === 1) lineValue = 1;  // Static Yang
      else if (headsCount === 0) lineValue = 0;  // Changing Yin

      this.tossResults.push(lineValue);
      this.coinTosses.push(coins);
      this.currentToss++;
    }

    if (this.currentToss === this.maxTosses) {
      // In a real application, we'd send the toss results to the backend
      // For now, we'll show a mock result
      alert('Consultation complete! In a real application, this would be sent to the backend to calculate your hexagram.');
    }
  }

  getLineSymbol(value: number): string {
    switch(value) {
      case 0: return '--- x ---';  // Changing Yin (broken with x)
      case 1: return '---   ---';  // Static Yin (broken line)
      case 2: return '---------';   // Static Yang (solid line)
      case 3: return '--- o ---';  // Changing Yang (solid with o)
      default: return '';
    }
  }

  getLineDescription(value: number): string {
    switch(value) {
      case 0: return 'Changing Yin (Old Yin)';
      case 1: return 'Static Yin (Young Yin)';
      case 2: return 'Static Yang (Young Yang)';
      case 3: return 'Changing Yang (Old Yang)';
      default: return '';
    }
  }
}