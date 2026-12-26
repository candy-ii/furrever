import { Component, OnInit, inject } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { AuthApi } from './auth-api';
import { NotificationDropdown } from './notification-dropdown/notification-dropdown';

@Component({
  imports: [RouterOutlet, RouterLink, NotificationDropdown],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App implements OnInit {
  // protected rather than private, so that app.html can read authApi.currentUser()
  protected readonly authApi = inject(AuthApi);
  private readonly router = inject(Router);

  ngOnInit() {
    this.authApi.loadCurrentUser();
  }

  logout() {
    this.authApi.logout().subscribe(() => this.router.navigate(['/']));
  }
}
