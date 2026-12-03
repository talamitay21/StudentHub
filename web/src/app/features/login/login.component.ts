import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-login',
  imports: [FormsModule, RouterLink],
  template: `
    <div class="card login">
      <h1>Sign in to StudentHub</h1>
      <form (ngSubmit)="submit()">
        <label>Email
          <input name="email" type="email" [(ngModel)]="email" required data-testid="login-email" />
        </label>
        <label>Password
          <input name="password" type="password" [(ngModel)]="password" required data-testid="login-password" />
        </label>
        @if (error()) {
          <p class="error" data-testid="login-error">{{ error() }}</p>
        }
        <button type="submit" class="primary" [disabled]="busy()" data-testid="login-submit">Sign in</button>
      </form>
      <p><a routerLink="/forgot-password" data-testid="login-forgot">Forgot your password?</a></p>
    </div>
  `,
  styles: `
    .login { max-width: 360px; margin: 3rem auto; display: flex; flex-direction: column; gap: 0.9rem; }
    form { display: flex; flex-direction: column; gap: 0.9rem; }
    button { align-self: flex-start; }
  `
})
export class LoginComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected email = '';
  protected password = '';
  protected readonly error = signal<string | null>(null);
  protected readonly busy = signal(false);

  protected submit(): void {
    this.busy.set(true);
    this.error.set(null);
    this.auth.login(this.email, this.password).subscribe({
      next: () => {
        const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl') ?? '/courses';
        this.router.navigateByUrl(returnUrl);
      },
      error: (err: unknown) => {
        this.busy.set(false);
        const unauthorized = err instanceof HttpErrorResponse && err.status === 401;
        this.error.set(unauthorized ? 'Invalid email or password.' : 'Sign-in failed. Check that the API is running.');
      }
    });
  }
}
