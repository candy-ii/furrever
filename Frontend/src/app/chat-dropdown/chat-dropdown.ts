import { Component, ElementRef, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthApi } from '../auth-api';
import { MessageApi } from '../message-api';

// the chat button in the header and the box that opens below it, which works like the bell in notification-dropdown
@Component({
  host: { '(document:click)': 'closeIfOutside($event)' }, // listens to clicks on the whole page
  imports: [RouterLink],
  selector: 'app-chat-dropdown',
  styleUrl: './chat-dropdown.css',
  templateUrl: './chat-dropdown.html',
})
export class ChatDropdown {
  private readonly element = inject<ElementRef<HTMLElement>>(ElementRef);
  protected readonly authApi = inject(AuthApi);
  protected readonly messageApi = inject(MessageApi);
  protected readonly open = signal(false);

  // loads again each time the box opens, so that it shows the newest messages
  protected toggle() {
    this.open.update((open) => !open);
    if (this.open()) this.messageApi.loadChats();
  }

  protected closeIfOutside(event: Event) {
    if (!this.element.nativeElement.contains(event.target as Node)) this.open.set(false);
  }
}
