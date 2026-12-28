import { Service, inject, signal } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { tap } from 'rxjs';

// mirrors what AuthController sends back after signing up or logging in
export interface CurrentUser {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  isAdmin: boolean;
}

// mirrors what ProfileController sends back, where null means the user hasn't filled that field in yet
export interface Profile {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  dateOfBirth: string; // "YYYY-MM-DD"
  city: string;
  state: string;
  country: string;
  address: string | null;
  profilePictureUrl: string | null;
  numberOfAnimals: number | null;
  animalTypes: string[];
  lookingToAdopt: boolean;
  visibility: ProfileVisibility;
}

// mirrors the ProfileVisibility enum in Backend/Models/User.cs
export type ProfileVisibility = 'AppliedListingsOnly' | 'AllUsers';

// what other users see on a public profile, which has an age instead of the birth date and leaves out
// the email, city, state and address
export interface PublicProfile {
  id: number;
  firstName: string;
  lastName: string;
  age: number;
  country: string;
  profilePictureUrl: string | null;
  numberOfAnimals: number | null;
  animalTypes: string[];
  lookingToAdopt: boolean;
}

export interface SignupData {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  city: string;
  state: string;
  country: string;
}

// everything in a profile except the id, plus the current password, which is only needed when the email changes
export type ProfileUpdate = Omit<Profile, 'id'> & { currentPassword?: string };

// every call to the backend about logging in and the user's own profile lives here,
// and it also remembers who is logged in so that every page sees the same thing
@Service()
export class AuthApi {
  private readonly http = inject(HttpClient);

  // the logged-in user, or null when nobody is logged in
  readonly currentUser = signal<CurrentUser | null>(null);

  // asks the backend who is logged in, which is needed when the page is first opened
  // because the login cookie may still be valid from an earlier visit
  loadCurrentUser() {
    this.http.get<CurrentUser>('/api/auth/me').subscribe({
      next: (user) => this.currentUser.set(user),
      error: () => this.currentUser.set(null),
    });
  }

  signup(data: SignupData) {
    return this.http
      .post<CurrentUser>('/api/auth/register', data)
      .pipe(tap((user) => this.currentUser.set(user)));
  }

  login(email: string, password: string) {
    return this.http
      .post<CurrentUser>('/api/auth/login', { email, password })
      .pipe(tap((user) => this.currentUser.set(user)));
  }

  logout() {
    return this.http.post('/api/auth/logout', {}).pipe(tap(() => this.currentUser.set(null)));
  }

  getProfile() {
    return this.http.get<Profile>('/api/profile');
  }

  // gives back the full Profile when the id is your own, and a PublicProfile when it is someone else's
  getProfileById(id: number) {
    return this.http.get<Profile | PublicProfile>(`/api/profile/${id}`);
  }

  // also refreshes currentUser, so that the header shows the new name straight away
  updateProfile(data: ProfileUpdate) {
    return this.http.put<Profile>('/api/profile', data).pipe(
      tap((p) =>
        this.currentUser.set({
          id: p.id,
          email: p.email,
          firstName: p.firstName,
          lastName: p.lastName,
          isAdmin: this.currentUser()?.isAdmin ?? false,
        }),
      ),
    );
  }

  changePassword(currentPassword: string, newPassword: string) {
    return this.http.put('/api/profile/password', { currentPassword, newPassword });
  }

  deleteAccount(currentPassword: string) {
    return this.http
      .delete('/api/profile', { body: { currentPassword } })
      .pipe(tap(() => this.currentUser.set(null)));
  }
}

// turns an error from the backend into one readable sentence, since the backend sends
// either plain text like "Email already in use." or a list of problems with each field
export function errorMessage(err: HttpErrorResponse): string {
  if (typeof err.error === 'string' && err.error) return err.error;
  if (err.error?.errors) return Object.values(err.error.errors).flat().join(' ');
  return 'Something went wrong. Is the backend running?';
}
