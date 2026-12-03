import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { AppUser, Course, Enrollment, PagedResult, Role, Student } from './models';

export interface CourseInput {
  code: string;
  title: string;
  description: string | null;
  teacherId: number | null;
  capacity: number;
}

export interface StudentInput {
  name: string;
  address: string | null;
  email: string;
  dateOfBirth: string | null;
  active: boolean;
}


export interface StudentUpdateInput extends StudentInput {
  id: number;
}

export interface UserInput {
  email: string;
  fullName: string;
  password: string;
  role: Role;
}

/** Calls to the StudentHub API. Paths go through the dev proxy or the same origin in production. */
@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);

  courses(): Observable<Course[]> {
    return this.http.get<Course[]>('/course/get-all');
  }

  createCourse(input: CourseInput): Observable<Course> {
    return this.http.post<Course>('/course/create', input);
  }

  updateCourse(id: number, input: CourseInput): Observable<Course> {
    return this.http.put<Course>('/course/update', { id, ...input });
  }

  deleteCourse(id: number): Observable<unknown> {
    return this.http.delete('/course/delete', { params: new HttpParams().set('id', id) });
  }

  forgotPassword(email: string): Observable<unknown> {
    return this.http.post('/auth/forgot-password', { email });
  }

  resetPassword(token: string, newPassword: string): Observable<unknown> {
    return this.http.post('/auth/reset-password', { token, newPassword });
  }

  students(): Observable<Student[]> {
    return this.http.get<Student[]>('/student/get-all');
  }

  createStudent(input: StudentInput): Observable<Student> {
    return this.http.post<Student>('/student/create', input);
  }

  users(role?: Role): Observable<AppUser[]> {
    let params = new HttpParams();
    if (role) {
      params = params.set('role', role);
    }
    return this.http.get<AppUser[]>('/user/get-all', { params });
  }

  createUser(input: UserInput): Observable<AppUser> {
    return this.http.post<AppUser>('/user/create', input);
  }

  enroll(studentId: number, courseId: number): Observable<Enrollment> {
    return this.http.post<Enrollment>('/enrollment/enroll', { studentId, courseId });
  }

  unenroll(studentId: number, courseId: number): Observable<unknown> {
    return this.http.delete('/enrollment/unenroll', {
      params: new HttpParams().set('studentId', studentId).set('courseId', courseId)
    });
  }

  enrollmentsByCourse(courseId: number): Observable<Enrollment[]> {
    return this.http.get<Enrollment[]>('/enrollment/by-course', { params: new HttpParams().set('courseId', courseId) });
  }

  updateStudent(input: StudentUpdateInput): Observable<Student> {
    return this.http.put<Student>('/student/update', input);
  }

  deleteStudent(id: number): Observable<unknown> {
    return this.http.delete('/student/delete', { params: new HttpParams().set('id', id) });
  }

  changeUserRole(id: number, role: Role): Observable<AppUser> {
    return this.http.put<AppUser>('/user/change-role', { id, role });
  }

  enrollmentsByStudent(studentId: number): Observable<Enrollment[]> {
    return this.http.get<Enrollment[]>('/enrollment/by-student', { params: new HttpParams().set('studentId', studentId) });
  }

  studentsPage(search: string, page: number, pageSize: number): Observable<PagedResult<Student>> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (search.trim()) {
      params = params.set('search', search.trim());
    }
    return this.http.get<PagedResult<Student>>('/student/page', { params });
  }

  usersPage(search: string, role: Role | '', page: number, pageSize: number): Observable<PagedResult<AppUser>> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (search.trim()) {
      params = params.set('search', search.trim());
    }
    if (role) {
      params = params.set('role', role);
    }
    return this.http.get<PagedResult<AppUser>>('/user/page', { params });
  }
}
