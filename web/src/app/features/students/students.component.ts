import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { Student } from '../../core/models';

@Component({
  selector: 'app-students',
  imports: [FormsModule],
  template: `
    <h1>Students</h1>
    @if (isAdmin()) {
      <section class="card">
        <h2>Add student</h2>
        <form class="form-grid" (ngSubmit)="create()">
          <label>Name <input name="name" [(ngModel)]="form.name" required data-testid="student-name" /></label>
          <label>Email <input name="email" type="email" [(ngModel)]="form.email" required data-testid="student-email" /></label>
          <label>Address <input name="address" [(ngModel)]="form.address" /></label>
          <label>Date of birth <input name="dob" type="date" [(ngModel)]="form.dateOfBirth" /></label>
          <button type="submit" class="primary" data-testid="student-create">Add</button>
        </form>
        @if (error()) { <p class="error" data-testid="students-error">{{ error() }}</p> }
      </section>
    }
    <section class="card">
      <label>Search by name
        <input name="search" [(ngModel)]="search" data-testid="student-search" />
      </label>
      <table data-testid="students-table">
        <thead><tr><th>Name</th><th>Email</th><th>Address</th><th>Date of birth</th></tr></thead>
        <tbody>
          @for (student of filtered(); track student.id) {
            <tr><td>{{ student.name }}</td><td>{{ student.email }}</td><td>{{ student.address }}</td><td>{{ student.dateOfBirth }}</td></tr>
          } @empty {
            <tr><td colspan="4" class="muted">No students found.</td></tr>
          }
        </tbody>
      </table>
    </section>
  `
})
export class StudentsComponent {
  private readonly api = inject(ApiService);
  private readonly auth = inject(AuthService);

  protected readonly isAdmin = computed(() => this.auth.user()?.role === 'Admin');
  protected readonly students = signal<Student[]>([]);
  protected readonly error = signal<string | null>(null);
  protected search = '';

  protected readonly filtered = computed(() => {
    const term = this.search.trim().toLowerCase();
    return term ? this.students().filter((s) => s.name.toLowerCase().includes(term)) : this.students();
  });

  protected form = { name: '', email: '', address: '', dateOfBirth: '' };

  constructor() {
    this.reload();
  }

  protected create(): void {
    this.error.set(null);
    this.api.createStudent({
      name: this.form.name,
      email: this.form.email,
      address: this.form.address || null,
      dateOfBirth: this.form.dateOfBirth || null,
      active: true
    }).subscribe({
      next: () => {
        this.form = { name: '', email: '', address: '', dateOfBirth: '' };
        this.reload();
      },
      error: () => this.error.set('Could not add the student.')
    });
  }

  private reload(): void {
    this.api.students().subscribe((list) => this.students.set(list));
  }
}
