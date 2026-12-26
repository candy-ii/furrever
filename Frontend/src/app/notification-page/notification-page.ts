import { Component, OnInit, computed, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AuthApi } from '../auth-api';
import { NotificationApi } from '../notification-api';

@Component({
  imports: [DatePipe, RouterLink],
  selector: 'app-notification-page',
  styleUrl: './notification-page.css',
  templateUrl: './notification-page.html',
})
export class NotificationPage implements OnInit {
  protected readonly authApi = inject(AuthApi);
  protected readonly notificationApi = inject(NotificationApi);

  // hides the "Mark all as read" button when there is nothing left to mark
  protected readonly hasUnread = computed(() => this.notificationApi.notifications()?.some((n) => !n.isRead) ?? false);

  ngOnInit() {
    this.notificationApi.load();
  }
}
