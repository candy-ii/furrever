import { Service, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';
import { errorMessage } from './auth-api';

// mirrors the ApplicationStatus enum in Backend/Models/Application.cs
export type ApplicationStatus = 'Pending' | 'Approved';

// one application that the logged-in user has sent
export interface MyApplication {
  id: number;
  listingId: number;
  petName: string;
  photoUrl: string;
  createdAt: string;
  status: ApplicationStatus;
}

// one application for one of the logged-in user's own pets, as shown in the list
export interface ReceivedApplication {
  id: number;
  listingId: number;
  firstName: string;
  lastName: string;
  profilePictureUrl: string | null;
  createdAt: string;
  status: ApplicationStatus;
}

// the same application opened by the pet's owner, with the applicant's details from their profile
export interface ApplicationReview {
  id: number;
  applicantId: number;
  petName: string;
  status: ApplicationStatus;
  firstName: string;
  lastName: string;
  profilePictureUrl: string | null;
  age: number;
  address: string | null;
  city: string;
  state: string;
  country: string;
  numberOfAnimals: number | null;
  animalTypes: string[];
}

// every call to the backend about adoption applications lives here, and it also remembers the user's own
// applications, so that the pet's popup and the list of applications always agree
@Service()
export class ApplicationApi {
  private readonly http = inject(HttpClient);

  // null until they have loaded
  readonly mine = signal<MyApplication[] | null>(null);
  readonly error = signal('');

  loadMine() {
    this.error.set('');
    this.http.get<MyApplication[]>('/api/application').subscribe({
      next: (list) => this.mine.set(list),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }

  apply(listingId: number) {
    return this.http.post('/api/application', { listingId });
  }

  revoke(id: number) {
    return this.http
      .delete(`/api/application/${id}`)
      .pipe(tap(() => this.mine.update((list) => list && list.filter((a) => a.id !== id))));
  }

  getReceived() {
    return this.http.get<ReceivedApplication[]>('/api/application/received');
  }

  getApplication(id: number) {
    return this.http.get<ApplicationReview>(`/api/application/${id}`);
  }

  approve(id: number) {
    return this.http.put(`/api/application/${id}/approve`, {});
  }

  // sets the application back to pending
  removeApproval(id: number) {
    return this.http.put(`/api/application/${id}/remove-approval`, {});
  }

  // deletes the application, which also removes it from the applicant's own list
  reject(id: number) {
    return this.http.delete(`/api/application/${id}`);
  }
}
