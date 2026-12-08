import { Service, signal } from '@angular/core';

// Lightweight active-user holder until authentication/login is added to Furrever.
@Service()
export class UserSession {
  private readonly storageKey = 'furrever_active_user';

  readonly presetUsers = ['Afnan', 'Sarah', 'Ifshar', 'Admin'];

  readonly currentUser = signal<string>(
    localStorage.getItem(this.storageKey) || 'Afnan'
  );

  // Bumped whenever notifications are read or created so the navbar badge refreshes.
  readonly notificationTick = signal(0);

  setUser(name: string) {
    const clean = name.trim() || 'Afnan';
    localStorage.setItem(this.storageKey, clean);
    this.currentUser.set(clean);
  }

  refreshNotifications() {
    this.notificationTick.update((n) => n + 1);
  }
}
