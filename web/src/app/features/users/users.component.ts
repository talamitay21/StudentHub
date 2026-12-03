import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { AppUser, Role } from '../../core/models';

@Component({
  selector: 'app-users',
  imports: [FormsModule],
  template: `
    <h1>Users</h1>
    <section class="card">
      <h2>Create user</h2>
      <form class="form-grid" (ngSubmit)="create()">
        <label>Full name <input name="fullName" [(ngModel)]="form.fullName" required data-testid="user-name" /></label>
        <label>Email <input name="email" type="email" [(ngModel)]="form.email" required data-testid="user-email" /></label>
        <label>Password <input name="password" type="password" [(ngModel)]="form.password" required minlength="8" data-testid="user-password" /></label>
        <label>Role
          <select name="role" [(ngModel)]="form.role" data-testid="user-role">
            <option value="Student">Student</option>
            <option value="Teacher">Teacher</option>
            <option value="Admin">Admin</option>
          </select>
        </label>
        <button type="submit" class="primary" data-testid="user-create">Create</button>
      </form>
      @if (error()) { <p class="error" data-testid="users-error">{{ error() }}</p> }
    </section>
    <section class="card">
      <table data-testid="users-table">
        <thead><tr><th>Name</th><th>Email</th><th>Role</th></tr></thead>
        <tbody>
          @for (user of users(); track user.id) {
            <tr><td>{{ user.fullName }}</td><td>{{ user.email }}</td><td>{{ user.role }}</td></tr>
          }
        </tbody>
      </table>
    </section>
  `
})
export class UsersComponent {
  private readonly api = inject(ApiService);

  protected readonly users = signal<AppUser[]>([]);
  protected readonly error = signal<string | null>(null);
  protected form: { fullName: string; email: string; password: string; role: Role } = {
    fullName: '', email: '', password: '', role: 'Student'
  };

  constructor() {
    this.reload();
  }

  protected create(): void {
    this.error.set(null);
    this.api.createUser({ ...this.form }).subscribe({
      next: () => {
        this.form = { fullName: '', email: '', password: '', role: 'Student' };
        this.reload();
      },
      error: (err: { status?: number }) =>
        this.error.set(err.status === 409 ? 'A user with this email already exists.' : 'Could not create the user.')
    });
  }

  private reload(): void {
    this.api.users().subscribe((list) => this.users.set(list));
  }
}
