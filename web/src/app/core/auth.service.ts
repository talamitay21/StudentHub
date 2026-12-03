import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, map, tap } from 'rxjs';
import { AuthTokenResponse, Role, SessionUser } from './models';

interface StoredSession extends AuthTokenResponse {
  expiresAt: number;
}

/**
 * Holds the signed-in user and bearer token. The session is kept in localStorage until the token expires.
 */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly storageKey = 'studenthub.session';

  private readonly sessionSignal = signal<StoredSession | null>(this.load());

  readonly user = computed<SessionUser | null>(() => this.sessionSignal()?.user ?? null);

  login(email: string, password: string): Observable<void> {
    return this.http.post<AuthTokenResponse>('/auth/login', { email, password }).pipe(
      tap((response) => this.store(response)),
      map(() => undefined)
    );
  }

  logout(): void {
    this.sessionSignal.set(null);
    localStorage.removeItem(this.storageKey);
    this.router.navigateByUrl('/login');
  }

  token(): string | null {
    return this.sessionSignal()?.accessToken ?? null;
  }

  hasRole(roles: Role[]): boolean {
    const user = this.user();
    return user !== null && roles.includes(user.role);
  }

  private store(response: AuthTokenResponse): void {
    const session: StoredSession = { ...response, expiresAt: Date.now() + response.expiresInSeconds * 1000 };
    this.sessionSignal.set(session);
    localStorage.setItem(this.storageKey, JSON.stringify(session));
  }

  private load(): StoredSession | null {
    const raw = localStorage.getItem(this.storageKey);
    if (!raw) {
      return null;
    }
    try {
      const session = JSON.parse(raw) as StoredSession;
      if (session.expiresAt > Date.now()) {
        return session;
      }
    } catch {
      // Corrupt entries are discarded below
    }
    localStorage.removeItem(this.storageKey);
    return null;
  }
}
