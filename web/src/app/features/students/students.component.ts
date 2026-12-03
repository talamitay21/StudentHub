import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { Student } from '../../core/models';

type StudentForm = { name: string; email: string; address: string; dateOfBirth: string; active: boolean };

@Component({
  selector: 'app-students',
  imports: [FormsModule],
  template: `
    <h1>Students</h1>
    @if (isAdmin()) {
      <section class="card">
        <h2>{{ editingId() ? 'Edit student' : 'Add student' }}</h2>
        <form class="form-grid" (ngSubmit)="save()">
          <label>Name <input name="name" [(ngModel)]="form.name" required data-testid="student-name" /></label>
          <label>Email <input name="email" type="email" [(ngModel)]="form.email" required data-testid="student-email" /></label>
          <label>Address <input name="address" [(ngModel)]="form.address" /></label>
          <label>Date of birth <input name="dob" type="date" [(ngModel)]="form.dateOfBirth" /></label>
          <label class="check"><input name="active" type="checkbox" [(ngModel)]="form.active" /> Active</label>
          <div class="actions">
            <button type="submit" class="primary" data-testid="student-save">{{ editingId() ? 'Save' : 'Add' }}</button>
            @if (editingId()) { <button type="button" class="small" (click)="cancelEdit()">Cancel</button> }
          </div>
        </form>
        @if (error()) { <p class="error" data-testid="students-error">{{ error() }}</p> }
      </section>
    }
    <section class="card">
      <label>Search by name
        <input name="search" [(ngModel)]="search" data-testid="student-search" />
      </label>
      <table data-testid="students-table">
        <thead><tr><th>Name</th><th>Email</th><th>Address</th><th>Date of birth</th><th>Active</th>@if (isAdmin()) {<th></th>}</tr></thead>
        <tbody>
          @for (student of filtered(); track student.id) {
            <tr [attr.data-student-name]="student.name">
              <td>{{ student.name }}</td><td>{{ student.email }}</td><td>{{ student.address }}</td>
              <td>{{ student.dateOfBirth }}</td><td>{{ student.active ? 'Yes' : 'No' }}</td>
              @if (isAdmin()) {
                <td class="actions">
                  <button class="small" (click)="startEdit(student)" data-testid="student-edit">Edit</button>
                  <button class="small danger" (click)="remove(student)" data-testid="student-delete">Delete</button>
                </td>
              }
            </tr>
          } @empty {
            <tr><td colspan="6" class="muted">No students found.</td></tr>
          }
        </tbody>
      </table>
    </section>
  `,
  styles: `.check { flex-direction: row; align-items: center; }`
})
export class StudentsComponent {
  private readonly api = inject(ApiService);
  private readonly auth = inject(AuthService);

  protected readonly isAdmin = computed(() => this.auth.user()?.role === 'Admin');
  protected readonly students = signal<Student[]>([]);
  protected readonly editingId = signal<number | null>(null);
  protected readonly error = signal<string | null>(null);
  protected search = '';

  protected readonly filtered = computed(() => {
    const term = this.search.trim().toLowerCase();
    return term ? this.students().filter((s) => s.name.toLowerCase().includes(term)) : this.students();
  });

  protected form: StudentForm = this.blankForm();

  constructor() {
    this.reload();
  }

  protected save(): void {
    this.error.set(null);
    const input = {
      name: this.form.name,
      email: this.form.email,
      address: this.form.address || null,
      dateOfBirth: this.form.dateOfBirth || null,
      active: this.form.active
    };
    const id = this.editingId();
    const request = id === null ? this.api.createStudent(input) : this.api.updateStudent({ id, ...input });
    request.subscribe({
      next: () => {
        this.cancelEdit();
        this.reload();
      },
      error: () => this.error.set('Could not save the student.')
    });
  }

  protected startEdit(student: Student): void {
    this.editingId.set(student.id);
    this.form = {
      name: student.name,
      email: student.email,
      address: student.address ?? '',
      dateOfBirth: student.dateOfBirth ? student.dateOfBirth.slice(0, 10) : '',
      active: student.active ?? true
    };
  }

  protected cancelEdit(): void {
    this.editingId.set(null);
    this.form = this.blankForm();
  }

  protected remove(student: Student): void {
    this.error.set(null);
    this.api.deleteStudent(student.id).subscribe({
      next: () => this.reload(),
      error: () => this.error.set('Could not delete the student.')
    });
  }

  private blankForm(): StudentForm {
    return { name: '', email: '', address: '', dateOfBirth: '', active: true };
  }

  private reload(): void {
    this.api.students().subscribe((list) => this.students.set(list));
  }
}
