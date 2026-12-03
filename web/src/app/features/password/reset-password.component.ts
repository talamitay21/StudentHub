import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';

const MINIMUM_PASSWORD_LENGTH = 12;

@Component({
  selector: 'app-reset-password',
  imports: [FormsModule, RouterLink],
  template: `
    <div class="card password-card">
      <h1>Choose a new password</h1>
      @if (!token) {
        <p class="error" data-testid="reset-missing">This link is incomplete. Request a new reset link.</p>
        <p><a routerLink="/forgot-password">Request a new link</a></p>
      } @else if (done()) {
        <p data-testid="reset-done">Your password has been changed. You can sign in with it now.</p>
        <p><a routerLink="/login" data-testid="reset-to-login">Go to sign in</a></p>
      } @else {
        <form (ngSubmit)="submit()">
          <label>New password
            <input name="password" type="password" [(ngModel)]="password" required data-testid="reset-password" />
          </label>
          <label>Confirm new password
            <input name="confirm" type="password" [(ngModel)]="confirm" required data-testid="reset-confirm" />
          </label>
          @if (error()) {
            <p class="error" data-testid="reset-error">{{ error() }}</p>
          }
          <button type="submit" class="primary" [disabled]="busy()" data-testid="reset-submit">Set new password</button>
        </form>
      }
    </div>
  `,
  styles: `
    .password-card { max-width: 360px; margin: 3rem auto; display: flex; flex-direction: column; gap: 0.9rem; }
    form { display: flex; flex-direction: column; gap: 0.9rem; }
    button { align-self: flex-start; }
  `
})
export class ResetPasswordComponent {
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);

  protected readonly token = this.route.snapshot.queryParamMap.get('token') ?? '';
  protected password = '';
  protected confirm = '';
  protected readonly busy = signal(false);
  protected readonly done = signal(false);
  protected readonly error = signal<string | null>(null);

  protected submit(): void {
    if (this.password.length < MINIMUM_PASSWORD_LENGTH) {
      this.error.set(`Use at least ${MINIMUM_PASSWORD_LENGTH} characters.`);
      return;
    }
    if (this.password !== this.confirm) {
      this.error.set('The two passwords do not match.');
      return;
    }

    this.busy.set(true);
    this.error.set(null);
    this.api.resetPassword(this.token, this.password).subscribe({
      next: () => {
        this.busy.set(false);
        this.done.set(true);
      },
      error: (err: unknown) => {
        this.busy.set(false);
        const invalidLink = err instanceof HttpErrorResponse && err.status === 400;
        this.error.set(invalidLink
          ? 'This reset link is invalid or has expired. Request a new one.'
          : 'Could not change the password. Check that the API is running.');
      }
    });
  }
}
