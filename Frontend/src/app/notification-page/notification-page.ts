import { Component, OnInit, inject } from '@angular/core';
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

  ngOnInit() {
    this.notificationApi.load();
  }
}
