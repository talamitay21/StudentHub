import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { Student } from '../../core/models';
import { PageState } from '../../core/shared-pager';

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
      <label>Name starts with
        <input name="search" [(ngModel)]="search" (ngModelChange)="onSearch()" data-testid="student-search" />
      </label>
      <table data-testid="students-table">
        <thead><tr><th>Name</th><th>Email</th><th>Address</th><th>Date of birth</th><th>Active</th>@if (isAdmin()) {<th></th>}</tr></thead>
        <tbody>
          @for (student of students(); track student.id) {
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
            <tr><td [attr.colspan]="isAdmin() ? 6 : 5" class="muted">No students found.</td></tr>
          }
        </tbody>
      </table>
      <div class="pager">
        <button class="small" [disabled]="!pager.canPrevious" (click)="go(-1)" data-testid="page-prev">Previous</button>
        <span class="muted" data-testid="page-info">Page {{ pager.page }} of {{ pager.totalPages }} ({{ pager.totalCount }} students)</span>
        <button class="small" [disabled]="!pager.canNext" (click)="go(1)" data-testid="page-next">Next</button>
      </div>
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
  protected readonly pager = new PageState();
  protected search = '';

  protected form: StudentForm = this.blankForm();

  constructor() {
    this.reload();
  }

  protected onSearch(): void {
    this.pager.page = 1;
    this.reload();
  }

  protected go(delta: number): void {
    this.pager.page += delta;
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
      error: (err: { status?: number }) => this.error.set(
        err.status === 409 ? 'A user with this email already exists.' : 'Could not save the student.'
      )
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
      error: (err: { status?: number }) => this.error.set(
        err.status === 409 ? 'This student is enrolled in a course. Remove the enrollments first.' : 'Could not delete the student.'
      )
    });
  }

  private blankForm(): StudentForm {
    return { name: '', email: '', address: '', dateOfBirth: '', active: true };
  }

  private reload(): void {
    this.api.studentsPage(this.search, this.pager.page, this.pager.pageSize).subscribe((result) => {
      this.students.set(result.items);
      this.pager.page = result.page;
      this.pager.update(result.totalCount, result.totalPages);
    });
  }
}
