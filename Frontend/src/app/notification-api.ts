import { Service, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { errorMessage } from './auth-api';

// mirrors what NotificationController sends back for one notification
export interface AppNotification {
  id: number;
  actorId: number | null; // null when a guest caused it
  actorPictureUrl: string | null;
  description: string;
  link: string | null; // the page that clicking it opens
  createdAt: string;
  isRead: boolean;
}

// every call to the backend about notifications lives here, and it also remembers the list,
// so that marking one as read in the bell's box updates the full page too
@Service()
export class NotificationApi {
  private readonly http = inject(HttpClient);

  // null while loading
  readonly notifications = signal<AppNotification[] | null>(null);
  readonly error = signal('');

  load() {
    this.notifications.set(null);
    this.error.set('');
    this.http.get<AppNotification[]>('/api/notification').subscribe({
      next: (list) => this.notifications.set(list),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }

  markAsRead(id: number) {
    this.http.put(`/api/notification/${id}/read`, {}).subscribe({
      next: () =>
        this.notifications.update((list) => list && list.map((n) => (n.id === id ? { ...n, isRead: true } : n))),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }

  markAllAsRead() {
    this.http.put('/api/notification/read-all', {}).subscribe({
      next: () => this.notifications.update((list) => list && list.map((n) => ({ ...n, isRead: true }))),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }
}
