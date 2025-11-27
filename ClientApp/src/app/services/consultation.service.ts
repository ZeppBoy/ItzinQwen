import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Consultation } from '../shared/models/consultation.model';

@Injectable({
  providedIn: 'root'
})
export class ConsultationService {
  private apiUrl = 'http://localhost:5000/api/consultations';

  constructor(private http: HttpClient) { }

  createConsultation(consultation: any): Observable<Consultation> {
    return this.http.post<Consultation>(`${this.apiUrl}`, consultation);
  }

  getConsultations(): Observable<Consultation[]> {
    return this.http.get<Consultation[]>(`${this.apiUrl}`);
  }

  getConsultation(id: string): Observable<Consultation> {
    return this.http.get<Consultation>(`${this.apiUrl}/${id}`);
  }

  updateNotes(id: string, notes: string): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}/notes`, { notes });
  }

  deleteConsultation(id: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }

  performToss(): Observable<any> {
    return this.http.post(`${this.apiUrl}/toss`, {});
  }
}