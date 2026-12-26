import { Component, OnInit, effect, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AuthApi } from './auth-api';
import { ForumApi } from './forum-api';
import { UserSession } from './user-session';

@Component({
  imports: [RouterOutlet, RouterLink, FormsModule],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App implements OnInit {
  // protected rather than private, so that app.html can read authApi.currentUser()
  protected readonly authApi = inject(AuthApi);
  private readonly router = inject(Router);
  private readonly forumApi = inject(ForumApi);
  protected readonly session = inject(UserSession);

  protected readonly unreadCount = signal<number>(0);

  constructor() {
    effect(() => {
      const user = this.session.currentUser();
      this.session.notificationTick();
      this.refreshUnread(user);
    });
  }

  ngOnInit() {
    this.authApi.loadCurrentUser();
    this.refreshUnread(this.session.currentUser());
  }

  logout() {
    this.authApi.logout().subscribe(() => this.router.navigate(['/']));
  }

  onUserChange(name: string) {
    this.session.setUser(name);
  }

  refreshUnread(user: string) {
    this.forumApi.getNotifications(user).subscribe({
      next: (list) => this.unreadCount.set(list.filter((n) => !n.isRead).length),
      error: () => this.unreadCount.set(0),
    });
  }
}
