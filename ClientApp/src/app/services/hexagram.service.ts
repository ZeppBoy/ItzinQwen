import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Hexagram } from '../shared/models/hexagram.model';

@Injectable({
  providedIn: 'root'
})
export class HexagramService {
  private apiUrl = 'http://localhost:5000/api/hexagrams';

  constructor(private http: HttpClient) { }

  getHexagrams(): Observable<Hexagram[]> {
    return this.http.get<Hexagram[]>(`${this.apiUrl}`);
  }

  getHexagram(id: number): Observable<Hexagram> {
    return this.http.get<Hexagram>(`${this.apiUrl}/${id}`);
  }

  getHexagramLines(id: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/${id}/lines`);
  }

  searchHexagrams(query: string): Observable<Hexagram[]> {
    return this.http.get<Hexagram[]>(`${this.apiUrl}/search?q=${query}`);
  }
}