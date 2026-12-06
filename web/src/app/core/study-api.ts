import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { BookStudy, Translation } from './models';

@Injectable({ providedIn: 'root' })
export class StudyApi {
  private readonly http = inject(HttpClient);

  book(id: string): Observable<BookStudy> {
    return this.http.get<BookStudy>(`/api/livros/${encodeURIComponent(id)}`);
  }

  translations(): Observable<Translation[]> {
    return this.http.get<Translation[]>('/api/traducoes');
  }
}
