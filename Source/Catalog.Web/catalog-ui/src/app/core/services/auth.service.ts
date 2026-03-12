import {
  Injectable,
  computed,
  signal,
  inject
} from '@angular/core';

import { ApiService } from './api.service';

interface LoginResponse {

  token: string;
  expiration: string;
  email: string;
  fullName: string;

}

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private api = inject(ApiService);

  private readonly tokenSignal =
    signal<string | null>(null);

  readonly isAuthenticated =
    computed(() => this.tokenSignal() !== null);

  login(email: string, password: string) {

    return this.api.post<LoginResponse>(
      'auth/login',
      { email, password }
    );

  }

  setToken(token: string) {
    this.tokenSignal.set(token);
  }

  token() {
    return this.tokenSignal();
  }

  logout() {
    this.tokenSignal.set(null);
  }

}