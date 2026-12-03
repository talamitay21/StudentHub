import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AuthService } from './auth.service';
import { AuthTokenResponse } from './models';

const response: AuthTokenResponse = {
  accessToken: 'token-123',
  tokenType: 'Bearer',
  expiresInSeconds: 3600,
  user: { id: 7, email: 'teacher@example.com', fullName: 'Test Teacher', role: 'Teacher' }
};

describe('AuthService', () => {
  let service: AuthService;
  let http: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])]
    });
    service = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
    localStorage.clear();
  });

  it('stores the session after a successful login', () => {
    service.login('teacher@example.com', 'secret').subscribe();

    http.expectOne('/auth/login').flush(response);

    expect(service.user()?.fullName).toBe('Test Teacher');
    expect(service.token()).toBe('token-123');
    expect(localStorage.getItem('studenthub.session')).toContain('token-123');
  });

  it('checks roles against the signed-in user', () => {
    service.login('teacher@example.com', 'secret').subscribe();
    http.expectOne('/auth/login').flush(response);

    expect(service.hasRole(['Teacher'])).toBe(true);
    expect(service.hasRole(['Admin'])).toBe(false);
  });

  it('clears the session on logout', () => {
    service.login('teacher@example.com', 'secret').subscribe();
    http.expectOne('/auth/login').flush(response);

    service.logout();

    expect(service.user()).toBeNull();
    expect(service.token()).toBeNull();
    expect(localStorage.getItem('studenthub.session')).toBeNull();
  });

  it('ignores and removes a stored session whose token has expired', () => {
    localStorage.setItem('studenthub.session', JSON.stringify({ ...response, expiresAt: Date.now() - 1000 }));
    rebuildService();

    expect(TestBed.inject(AuthService).user()).toBeNull();
    expect(localStorage.getItem('studenthub.session')).toBeNull();
  });

  it('restores a stored session that is still valid', () => {
    localStorage.setItem('studenthub.session', JSON.stringify({ ...response, expiresAt: Date.now() + 60_000 }));
    rebuildService();

    expect(TestBed.inject(AuthService).user()?.role).toBe('Teacher');
  });

  function rebuildService(): void {
    TestBed.resetTestingModule();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])]
    });
  }
});
