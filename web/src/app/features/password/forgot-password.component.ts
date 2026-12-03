import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';

@Component({
  selector: 'app-forgot-password',
  imports: [FormsModule, RouterLink],
  template: `
    <div class="card password-card">
      <h1>Forgot your password?</h1>
      @if (sent()) {
        <p data-testid="forgot-message">
          If an account exists for that email, a reset link has been sent. Check your inbox.
        </p>
        <p><a routerLink="/login">Back to sign in</a></p>
      } @else {
        <p class="muted">Enter your email and we will send you a link to choose a new password.</p>
        <form (ngSubmit)="submit()">
          <label>Email
            <input name="email" type="email" [(ngModel)]="email" required data-testid="forgot-email" />
          </label>
          @if (error()) {
            <p class="error" data-testid="forgot-error">{{ error() }}</p>
          }
          <button type="submit" class="primary" [disabled]="busy()" data-testid="forgot-submit">Send reset link</button>
        </form>
        <p><a routerLink="/login">Back to sign in</a></p>
      }
    </div>
  `,
  styles: `
    .password-card { max-width: 360px; margin: 3rem auto; display: flex; flex-direction: column; gap: 0.9rem; }
    form { display: flex; flex-direction: column; gap: 0.9rem; }
    button { align-self: flex-start; }
  `
})
export class ForgotPasswordComponent {
  private readonly api = inject(ApiService);

  protected email = '';
  protected readonly busy = signal(false);
  protected readonly sent = signal(false);
  protected readonly error = signal<string | null>(null);

  protected submit(): void {
    this.busy.set(true);
    this.error.set(null);
    this.api.forgotPassword(this.email).subscribe({
      // The same message is shown whether or not the email has an account
      next: () => {
        this.busy.set(false);
        this.sent.set(true);
      },
      error: () => {
        this.busy.set(false);
        this.error.set('Could not send the request. Check that the API is running.');
      }
    });
  }
}
