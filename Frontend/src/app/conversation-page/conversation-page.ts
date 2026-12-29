import { Component, ElementRef, Injector, OnInit, afterNextRender, effect, inject, signal, viewChild } from '@angular/core';
import { DatePipe } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { AuthApi, errorMessage } from '../auth-api';
import { Conversation, MessageApi } from '../message-api';
import { InboxPage } from '../inbox-page/inbox-page';

// the page for /messages/:userId, which is the chat with one person, next to the list of all the chats
@Component({
  imports: [DatePipe, FormsModule, InboxPage, RouterLink],
  selector: 'app-conversation-page',
  styleUrl: './conversation-page.css',
  templateUrl: './conversation-page.html',
})
export class ConversationPage implements OnInit {
  protected readonly authApi = inject(AuthApi);
  protected readonly router = inject(Router);
  private readonly messageApi = inject(MessageApi);
  private readonly route = inject(ActivatedRoute);
  private readonly injector = inject(Injector);

  private readonly list = viewChild<ElementRef<HTMLElement>>('list'); // the box with the messages, once it is on the page

  protected readonly conversation = signal<Conversation | null>(null); // null until the backend answers
  protected readonly error = signal('');
  protected text = ''; // the message being typed
  private loading?: Subscription; // the question to the backend about the chat that is opening

  constructor() {
    // adds a message from this person as soon as it arrives, while the ones from others only change the chat button
    // and the list
    this.messageApi.received.pipe(takeUntilDestroyed()).subscribe((message) => {
      if (message.senderId !== this.conversation()?.user.id) return;
      this.conversation.update((c) => c && { ...c, messages: [...c.messages, message] });
      this.messageApi.markAsRead(message.senderId);
    });

    // scrolls down to the newest message once the page has drawn it, each time the messages change
    effect(() => {
      const list = this.list()?.nativeElement;
      if (!this.conversation() || !list) return;
      afterNextRender(() => (list.scrollTop = list.scrollHeight), { injector: this.injector });
    });
  }

  // listens to the :userId in the url, because going from one chat to another reuses this same page
  ngOnInit() {
    this.route.paramMap.subscribe((params) => this.load(Number(params.get('userId'))));
  }

  private load(userId: number) {
    this.loading?.unsubscribe(); // cancels the chat before this one, whose answer could still arrive after this one's
    this.conversation.set(null);
    this.error.set('');
    this.text = '';
    this.loading = this.messageApi.getConversation(userId).subscribe({
      next: (conversation) => {
        this.conversation.set(conversation);
        this.messageApi.markAsRead(userId);
      },
      error: (err) => this.error.set(errorMessage(err)),
    });
  }

  protected send(userId: number) {
    const text = this.text.trim();
    if (!text) return;

    this.error.set('');
    this.messageApi.send(userId, text).subscribe({
      next: (message) => {
        if (userId !== this.conversation()?.user.id) return; // another chat has been opened in the meantime
        this.text = '';
        this.conversation.update((c) => c && { ...c, messages: [...c.messages, message] });
      },
      error: (err) => this.error.set(errorMessage(err)),
    });
  }
}
