import { Routes } from '@angular/router';
import { authGuard, roleGuard } from './core/auth.guard';
import { LoginComponent } from './features/login/login.component';
import { CoursesComponent } from './features/courses/courses.component';
import { StudentsComponent } from './features/students/students.component';
import { UsersComponent } from './features/users/users.component';
import { ForgotPasswordComponent } from './features/password/forgot-password.component';
import { ResetPasswordComponent } from './features/password/reset-password.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'forgot-password', component: ForgotPasswordComponent },
  { path: 'reset-password', component: ResetPasswordComponent },
  { path: 'courses', component: CoursesComponent, canActivate: [authGuard] },
  {
    path: 'students',
    component: StudentsComponent,
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Admin', 'Teacher'] }
  },
  {
    path: 'users',
    component: UsersComponent,
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Admin'] }
  },
  { path: '', pathMatch: 'full', redirectTo: 'courses' },
  { path: '**', redirectTo: 'courses' }
];
