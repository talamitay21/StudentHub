import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { AppUser, Role } from '../../core/models';
import { PageState } from '../../core/shared-pager';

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
      <div class="form-grid">
        <label>Name starts with
          <input name="search" [(ngModel)]="search" (ngModelChange)="onFilter()" data-testid="users-search" />
        </label>
        <label>Role
          <select name="roleFilter" [(ngModel)]="roleFilter" (ngModelChange)="onFilter()" data-testid="users-role-filter">
            <option value="">All roles</option>
            <option value="Admin">Admin</option>
            <option value="Teacher">Teacher</option>
            <option value="Student">Student</option>
          </select>
        </label>
      </div>
      <table data-testid="users-table">
        <thead><tr><th>Name</th><th>Email</th><th>Role</th></tr></thead>
        <tbody>
          @for (user of users(); track user.id) {
            <tr [attr.data-user-email]="user.email">
              <td>{{ user.fullName }}</td>
              <td>{{ user.email }}</td>
              <td>
                <select [value]="user.role" [disabled]="user.id === myId()" (change)="changeRole(user, $any($event.target).value)" data-testid="user-role-change">
                  <option value="Student">Student</option>
                  <option value="Teacher">Teacher</option>
                  <option value="Admin">Admin</option>
                </select>
                @if (user.id === myId()) { <span class="muted"> (you)</span> }
              </td>
            </tr>
          } @empty {
            <tr><td colspan="3" class="muted">No users found.</td></tr>
          }
        </tbody>
      </table>
      <div class="pager">
        <button class="small" [disabled]="!pager.canPrevious" (click)="go(-1)" data-testid="page-prev">Previous</button>
        <span class="muted" data-testid="page-info">Page {{ pager.page }} of {{ pager.totalPages }} ({{ pager.totalCount }} users)</span>
        <button class="small" [disabled]="!pager.canNext" (click)="go(1)" data-testid="page-next">Next</button>
      </div>
      @if (roleError()) { <p class="error" data-testid="role-error">{{ roleError() }}</p> }
    </section>
  `
})
export class UsersComponent {
  private readonly api = inject(ApiService);
  private readonly auth = inject(AuthService);

  protected readonly myId = computed(() => this.auth.user()?.id ?? null);
  protected readonly users = signal<AppUser[]>([]);
  protected readonly error = signal<string | null>(null);
  protected readonly roleError = signal<string | null>(null);
  protected readonly pager = new PageState();
  protected search = '';
  protected roleFilter: Role | '' = '';
  protected form: { fullName: string; email: string; password: string; role: Role } = {
    fullName: '', email: '', password: '', role: 'Student'
  };

  constructor() {
    this.reload();
  }

  protected onFilter(): void {
    this.pager.page = 1;
    this.reload();
  }

  protected go(delta: number): void {
    this.pager.page += delta;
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

  protected changeRole(user: AppUser, role: string): void {
    this.roleError.set(null);
    this.api.changeUserRole(user.id, role as Role).subscribe({
      next: () => this.reload(),
      error: () => {
        this.roleError.set('Could not change the role.');
        this.reload();
      }
    });
  }

  private reload(): void {
    this.api.usersPage(this.search, this.roleFilter, this.pager.page, this.pager.pageSize).subscribe((result) => {
      this.users.set(result.items);
      this.pager.page = result.page;
      this.pager.update(result.totalCount, result.totalPages);
    });
  }
}
