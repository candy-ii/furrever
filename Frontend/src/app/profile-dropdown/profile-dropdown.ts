import { Component, ElementRef, effect, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthApi, Profile, errorMessage } from '../auth-api';

// the user's picture and name in the header and the box with their profile that opens below them, which works like the bell
// in notification-dropdown
@Component({
  host: {
    '(document:click)': 'closeIfOutside($event)', // listens to clicks on the whole page
    '(window:popstate)': 'open.set(false)', // and to the browser's back button, since the box almost fills a phone
  },
  imports: [RouterLink],
  selector: 'app-profile-dropdown',
  styleUrl: './profile-dropdown.css',
  templateUrl: './profile-dropdown.html',
})
export class ProfileDropdown {
  private readonly element = inject<ElementRef<HTMLElement>>(ElementRef);
  protected readonly authApi = inject(AuthApi);
  private readonly router = inject(Router);
  protected readonly open = signal(false);
  protected readonly profile = signal<Profile | null>(null); // null until the backend answers
  protected readonly error = signal('');

  constructor() {
    // loads the profile right away, since the button shows the picture, and again whenever currentUser changes, such as
    // after editing the profile
    effect(() => {
      if (this.authApi.currentUser()) this.load();
    });
  }

  // loads again each time the box opens, like the other two boxes in the header, in case it went wrong the last time
  protected toggle() {
    this.open.update((open) => !open);
    if (this.open()) this.load();
  }

  private load() {
    this.error.set('');
    this.authApi.getProfile().subscribe({
      next: (p) => this.profile.set(p),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }

  protected logout() {
    this.authApi.logout().subscribe(() => this.router.navigate(['/']));
  }

  protected closeIfOutside(event: Event) {
    if (!this.element.nativeElement.contains(event.target as Node)) this.open.set(false);
  }
}
