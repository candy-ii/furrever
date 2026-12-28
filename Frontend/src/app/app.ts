import { Component, OnInit, effect, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthApi } from './auth-api';
import { NotificationApi } from './notification-api';
import { ChatDropdown } from './chat-dropdown/chat-dropdown';
import { NotificationDropdown } from './notification-dropdown/notification-dropdown';

@Component({
  imports: [RouterOutlet, RouterLink, RouterLinkActive, ChatDropdown, NotificationDropdown],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App implements OnInit {
  // protected rather than private, so that app.html can read authApi.currentUser()
  protected readonly authApi = inject(AuthApi);
  private readonly notificationApi = inject(NotificationApi);
  protected readonly router = inject(Router);

  constructor() {
    // loads the notifications as soon as it is known who is logged in, so that the number on the bell is right from the start
    effect(() => {
      if (this.authApi.currentUser()) this.notificationApi.load();
    });
  }

  ngOnInit() {
    this.authApi.loadCurrentUser();
  }

  logout() {
    this.authApi.logout().subscribe(() => this.router.navigate(['/']));
  }
}
