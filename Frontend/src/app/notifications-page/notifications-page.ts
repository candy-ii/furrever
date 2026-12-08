import { Component, OnInit, effect, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { ForumApi } from '../forum-api';
import { AppNotification } from '../forum';
import { UserSession } from '../user-session';

@Component({
  selector: 'app-notifications-page',
  imports: [RouterLink, DatePipe],
  templateUrl: './notifications-page.html',
  styleUrl: './notifications-page.css',
})
export class NotificationsPage implements OnInit {
  private readonly forumApi = inject(ForumApi);
  protected readonly session = inject(UserSession);

  protected readonly notifications = signal<AppNotification[]>([]);

  constructor() {
    // Automatically reload notifications whenever the active user changes.
    effect(() => {
      const user = this.session.currentUser();
      this.loadFor(user);
    });
  }

  ngOnInit() {
    this.loadFor(this.session.currentUser());
  }

  loadFor(user: string) {
    this.forumApi.getNotifications(user).subscribe((list) => this.notifications.set(list));
  }

  markRead(id: number) {
    this.forumApi.markNotificationRead(id).subscribe(() => {
      this.loadFor(this.session.currentUser());
      this.session.refreshNotifications();
    });
  }

  markAllRead() {
    this.forumApi.markAllNotificationsRead(this.session.currentUser()).subscribe(() => {
      this.loadFor(this.session.currentUser());
      this.session.refreshNotifications();
    });
  }
}
