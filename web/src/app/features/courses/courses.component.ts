import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService, CourseInput } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { AppUser, Course, Enrollment } from '../../core/models';

@Component({
  selector: 'app-courses',
  imports: [FormsModule, DatePipe],
  template: `
    <h1>Courses</h1>

    @if (canCreateCourses()) {
      <section class="card">
        <h2>{{ editingId() ? 'Edit course' : 'Add course' }}</h2>
        <form class="form-grid" (ngSubmit)="save()">
          <label>Code <input name="code" [(ngModel)]="form.code" required maxlength="20" data-testid="course-code" /></label>
          <label>Title <input name="title" [(ngModel)]="form.title" required maxlength="200" data-testid="course-title" /></label>
          <label>Capacity <input name="capacity" type="number" min="1" [(ngModel)]="form.capacity" required data-testid="course-capacity" /></label>
          <label>Description <input name="description" [(ngModel)]="form.description" /></label>
          @if (isAdmin()) {
            <label>Teacher
              <select name="teacher" [(ngModel)]="form.teacherId" data-testid="course-teacher">
                <option [ngValue]="null">No teacher</option>
                @for (teacher of teachers(); track teacher.id) {
                  <option [ngValue]="teacher.id">{{ teacher.fullName }}</option>
                }
              </select>
            </label>
          }
          <div class="actions">
            <button type="submit" class="primary" data-testid="course-save">{{ editingId() ? 'Save' : 'Add' }}</button>
            @if (editingId()) { <button type="button" class="small" (click)="cancelEdit()">Cancel</button> }
          </div>
        </form>
        @if (formError()) { <p class="error" data-testid="course-error">{{ formError() }}</p> }
      </section>
    }

    <section class="card">
      <table data-testid="courses-table">
        <thead>
          <tr><th>Code</th><th>Title</th><th>Enrolled</th><th>Capacity</th><th>Actions</th></tr>
        </thead>
        <tbody>
          @for (course of courses(); track course.id) {
            <tr [attr.data-course-code]="course.code">
              <td>{{ course.code }}</td>
              <td>{{ course.title }}</td>
              <td>{{ course.enrolledCount }}</td>
              <td>{{ course.capacity }}</td>
              <td class="actions">
                @if (isStudent()) {
                  <button class="small" (click)="enrollSelf(course)" data-testid="enroll-self">Enroll</button>
                }
                @if (isAdmin() && students().length) {
                  <button class="small" (click)="enrollPicked(course)" data-testid="enroll-picked">Enroll selected student</button>
                }
                @if (canManage(course)) {
                  <button class="small" (click)="startEdit(course)" data-testid="course-edit">Edit</button>
                  <button class="small danger" (click)="remove(course)" data-testid="course-delete">Delete</button>
                  <button class="small" (click)="showRoster(course)" data-testid="course-roster">Roster</button>
                }
              </td>
            </tr>
          } @empty {
            <tr><td colspan="5" class="muted">No courses yet.</td></tr>
          }
        </tbody>
      </table>
      @if (actionError()) { <p class="error" data-testid="courses-error">{{ actionError() }}</p> }
    </section>

    @if (isStudent()) {
      <section class="card" data-testid="my-enrollments">
        <h2>My enrollments</h2>
        <table>
          <thead><tr><th>Course</th><th>Enrolled on</th><th></th></tr></thead>
          <tbody>
            @for (row of myEnrollments(); track row.id) {
              <tr [attr.data-my-course]="row.courseCode">
                <td>{{ row.courseCode }}</td>
                <td>{{ row.enrolledOn | date: 'mediumDate' }}</td>
                <td><button class="small danger" (click)="leave(row)" data-testid="leave-course">Leave</button></td>
              </tr>
            } @empty {
              <tr><td colspan="3" class="muted">You are not enrolled in any course.</td></tr>
            }
          </tbody>
        </table>
      </section>
    }

    @if (isAdmin()) {
      <section class="card">
        <label>Student to enroll
          <select name="pickedStudent" [(ngModel)]="pickedStudentId" data-testid="student-picker">
            <option [ngValue]="null">Choose a student</option>
            @for (student of students(); track student.id) {
              <option [ngValue]="student.id">{{ student.fullName }} ({{ student.email }})</option>
            }
          </select>
        </label>
      </section>
    }

    @if (roster(); as list) {
      <section class="card" data-testid="roster">
        <h2>Roster: {{ rosterTitle() }}</h2>
        <table>
          <thead><tr><th>Student</th><th>Enrolled on</th><th></th></tr></thead>
          <tbody>
            @for (row of list; track row.id) {
              <tr>
                <td>{{ row.studentName }}</td>
                <td>{{ row.enrolledOn | date: 'mediumDate' }}</td>
                <td>
                  @if (isAdmin()) {
                    <button class="small danger" (click)="unenroll(row)" data-testid="unenroll">Remove</button>
                  }
                </td>
              </tr>
            } @empty {
              <tr><td colspan="3" class="muted">No students enrolled.</td></tr>
            }
          </tbody>
        </table>
      </section>
    }
  `
})
export class CoursesComponent {
  private readonly api = inject(ApiService);
  private readonly auth = inject(AuthService);

  protected readonly courses = signal<Course[]>([]);
  protected readonly students = signal<AppUser[]>([]);
  protected readonly teachers = signal<AppUser[]>([]);
  protected readonly myEnrollments = signal<Enrollment[]>([]);
  protected readonly editingId = signal<number | null>(null);
  protected readonly formError = signal<string | null>(null);
  protected readonly actionError = signal<string | null>(null);
  protected readonly roster = signal<Enrollment[] | null>(null);
  protected readonly rosterTitle = signal('');

  protected readonly isAdmin = computed(() => this.auth.user()?.role === 'Admin');
  protected readonly isTeacher = computed(() => this.auth.user()?.role === 'Teacher');
  protected readonly isStudent = computed(() => this.auth.user()?.role === 'Student');
  protected readonly canCreateCourses = computed(() => this.isAdmin() || this.isTeacher());

  protected form: { code: string; title: string; description: string; capacity: number; teacherId: number | null } = this.blankForm();
  protected pickedStudentId: number | null = null;

  constructor() {
    this.reload();
    if (this.isAdmin()) {
      this.api.users('Student').subscribe((list) => this.students.set(list));
      this.api.users('Teacher').subscribe((list) => this.teachers.set(list));
    }
    if (this.isStudent()) {
      this.reloadMyEnrollments();
    }
  }

  /** Admins manage every course; teachers only the ones they teach */
  protected canManage(course: Course): boolean {
    const user = this.auth.user();
    if (!user) {
      return false;
    }
    return user.role === 'Admin' || (user.role === 'Teacher' && course.teacherId === user.id);
  }

  protected save(): void {
    this.formError.set(null);
    const input: CourseInput = {
      code: this.form.code,
      title: this.form.title,
      description: this.form.description || null,
      teacherId: this.isAdmin() ? this.form.teacherId : null,
      capacity: Number(this.form.capacity)
    };
    const id = this.editingId();
    const request = id === null ? this.api.createCourse(input) : this.api.updateCourse(id, input);
    request.subscribe({
      next: () => {
        this.cancelEdit();
        this.reload();
      },
      error: (err: { status?: number }) =>
        this.formError.set(err.status === 409 ? 'That course code is already in use.' : 'Could not save the course.')
    });
  }

  protected startEdit(course: Course): void {
    this.editingId.set(course.id);
    this.form = {
      code: course.code,
      title: course.title,
      description: course.description ?? '',
      capacity: course.capacity,
      teacherId: course.teacherId
    };
  }

  protected cancelEdit(): void {
    this.editingId.set(null);
    this.form = this.blankForm();
  }

  protected remove(course: Course): void {
    this.actionError.set(null);
    this.api.deleteCourse(course.id).subscribe({
      next: () => this.reload(),
      error: () => this.actionError.set('Could not delete the course.')
    });
  }

  protected enrollSelf(course: Course): void {
    const studentId = this.auth.user()?.id;
    if (studentId) {
      this.enroll(studentId, course);
    }
  }

  protected enrollPicked(course: Course): void {
    if (this.pickedStudentId !== null) {
      this.enroll(this.pickedStudentId, course);
    } else {
      this.actionError.set('Choose a student first.');
    }
  }

  protected showRoster(course: Course): void {
    this.rosterTitle.set(`${course.code} ${course.title}`);
    this.api.enrollmentsByCourse(course.id).subscribe({
      next: (list) => this.roster.set(list),
      error: () => this.actionError.set('Could not load the roster.')
    });
  }

  protected unenroll(row: Enrollment): void {
    const courseId = row.courseId;
    this.api.unenroll(row.studentId, courseId).subscribe({
      next: () => {
        this.api.enrollmentsByCourse(courseId).subscribe((list) => this.roster.set(list));
        this.reload();
      },
      error: () => this.actionError.set('Could not remove the student.')
    });
  }

  protected leave(row: Enrollment): void {
    const studentId = this.auth.user()?.id;
    if (studentId === undefined) {
      return;
    }
    this.actionError.set(null);
    this.api.unenroll(studentId, row.courseId).subscribe({
      next: () => {
        this.reloadMyEnrollments();
        this.reload();
      },
      error: () => this.actionError.set('Could not leave the course.')
    });
  }

  private enroll(studentId: number, course: Course): void {
    this.actionError.set(null);
    this.api.enroll(studentId, course.id).subscribe({
      next: () => {
        this.reload();
        if (this.isStudent()) {
          this.reloadMyEnrollments();
        }
      },
      error: (err: { status?: number }) => this.actionError.set(
        err.status === 409 ? `Could not enroll: ${course.code} is full or already joined.` : 'Could not enroll.'
      )
    });
  }

  private reloadMyEnrollments(): void {
    const studentId = this.auth.user()?.id;
    if (studentId !== undefined) {
      this.api.enrollmentsByStudent(studentId).subscribe((list) => this.myEnrollments.set(list));
    }
  }

  private blankForm() {
    return { code: '', title: '', description: '', capacity: 30, teacherId: null as number | null };
  }

  private reload(): void {
    this.api.courses().subscribe((list) => this.courses.set(list));
  }
}
