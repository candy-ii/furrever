import { Component, OnInit, effect, inject, signal } from '@angular/core';
import { RouterOutlet, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { PetApi } from './pet-api';
import { Pet } from './pet';
import { ForumApi } from './forum-api';
import { UserSession } from './user-session';

@Component({
  imports: [RouterOutlet, RouterLink, FormsModule],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App implements OnInit {
  private readonly petApi = inject(PetApi);
  private readonly forumApi = inject(ForumApi);
  protected readonly session = inject(UserSession);

  protected readonly pets = signal<Pet[]>([]);
  protected readonly unreadCount = signal<number>(0);

  constructor() {
    effect(() => {
      const user = this.session.currentUser();
      this.session.notificationTick();
      this.refreshUnread(user);
    });
  }

  ngOnInit() {
    this.petApi.getPets().subscribe((pets) => this.pets.set(pets));
    this.refreshUnread(this.session.currentUser());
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
