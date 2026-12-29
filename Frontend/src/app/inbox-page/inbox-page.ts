import { Component, OnInit, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthApi } from '../auth-api';
import { MessageApi } from '../message-api';

// the page for /messages, which lists all of the user's chats, and also the list next to an open chat in conversation-page
@Component({
  imports: [DatePipe, RouterLink, RouterLinkActive],
  selector: 'app-inbox-page',
  styleUrl: './inbox-page.css',
  templateUrl: './inbox-page.html',
})
export class InboxPage implements OnInit {
  protected readonly authApi = inject(AuthApi);
  protected readonly messageApi = inject(MessageApi);
  protected readonly router = inject(Router);

  ngOnInit() {
    if (this.authApi.currentUser()) this.messageApi.loadChats();
  }
}
