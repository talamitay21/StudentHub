export type Role = 'Admin' | 'Teacher' | 'Student';

export interface SessionUser {
  id: number;
  email: string;
  fullName: string;
  role: Role;
}

export interface AuthTokenResponse {
  accessToken: string;
  tokenType: string;
  expiresInSeconds: number;
  user: SessionUser;
}

export interface Course {
  id: number;
  code: string;
  title: string;
  description: string | null;
  teacherId: number | null;
  capacity: number;
  enrolledCount: number;
}

export interface Student {
  id: number;
  name: string;
  address: string | null;
  email: string;
  dateOfBirth: string | null;
  active: boolean | null;
}

export interface Enrollment {
  id: number;
  studentId: number;
  studentName: string;
  courseId: number;
  courseCode: string;
  enrolledOn: string;
}

export interface AppUser {
  id: number;
  email: string;
  fullName: string;
  role: Role;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}
