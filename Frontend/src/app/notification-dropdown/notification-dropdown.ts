import { Component, ElementRef, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { NotificationApi } from '../notification-api';

// the bell in the header and the box that opens below it
@Component({
  host: { '(document:click)': 'closeIfOutside($event)' }, // listens to clicks on the whole page
  imports: [DatePipe, RouterLink],
  selector: 'app-notification-dropdown',
  styleUrl: './notification-dropdown.css',
  templateUrl: './notification-dropdown.html',
})
export class NotificationDropdown {
  private readonly element = inject<ElementRef<HTMLElement>>(ElementRef);
  protected readonly notificationApi = inject(NotificationApi);
  protected readonly open = signal(false);

  // the number on the bell, which updates by itself whenever the shared list changes
  protected readonly unreadCount = computed(
    () => this.notificationApi.notifications()?.filter((n) => !n.isRead).length ?? 0,
  );

  // loads again each time the box opens, so that it shows the newest notifications
  protected toggle() {
    this.open.update((open) => !open);
    if (this.open()) this.notificationApi.load();
  }

  protected closeIfOutside(event: Event) {
    if (!this.element.nativeElement.contains(event.target as Node)) this.open.set(false);
  }
}
