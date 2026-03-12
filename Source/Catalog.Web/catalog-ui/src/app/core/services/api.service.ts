import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class ApiService {

  private http = inject(HttpClient);

  private readonly baseUrl =
    'http://localhost:5000/api';

  get<T>(endpoint: string) {
    return this.http.get<T>(
      `${this.baseUrl}/${endpoint}`
    );
  }

  post<T>(endpoint: string, body: unknown) {
    return this.http.post<T>(
      `${this.baseUrl}/${endpoint}`,
      body
    );
  }

}