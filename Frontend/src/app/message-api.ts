import { Service, computed, effect, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { Subject, tap } from 'rxjs';
import { AuthApi, errorMessage } from './auth-api';

// the other person in a conversation, whose name is "[Deleted User]" when they have deleted their account
export interface ChatUser {
  id: number;
  name: string;
  profilePictureUrl: string | null;
  isDeleted: boolean;
}

export interface ChatMessage {
  id: number;
  senderId: number;
  text: string;
  sentAt: string;
}

// one conversation as shown in the inbox and in the chat button's box
export interface Chat {
  user: ChatUser;
  lastMessage: ChatMessage;
  unreadCount: number;
}

// one conversation opened, with all its messages
export interface Conversation {
  user: ChatUser;
  messages: ChatMessage[];
}

// every call to the backend about messages lives here, and it also remembers the list of chats, so that the chat button
// and the inbox always agree
@Service()
export class MessageApi {
  private readonly http = inject(HttpClient);
  private readonly authApi = inject(AuthApi);

  // null until they have loaded, and for guests
  readonly chats = signal<Chat[] | null>(null);
  readonly error = signal('');

  // the number on the chat button
  readonly unreadCount = computed(() => (this.chats() ?? []).reduce((sum, chat) => sum + chat.unreadCount, 0));

  // passes on each new message the moment it arrives, which the open conversation listens to
  readonly received = new Subject<ChatMessage>();

  private connection?: HubConnection; // the open line to ChatHub in the backend
  private readonly myId = computed(() => this.authApi.currentUser()?.id);

  constructor() {
    // loads the chats and opens the line whenever someone logs in, and forgets and closes both when they log out
    effect(() => {
      const loggedIn = this.myId() !== undefined;
      this.connection?.stop();
      this.connection = undefined;
      if (loggedIn) {
        this.loadChats();
        this.connect();
      } else {
        this.chats.set(null);
      }
    });
  }

  private connect() {
    const connection = new HubConnectionBuilder().withUrl('/api/chathub').withAutomaticReconnect().build();

    // the name has to match the one MessageController sends
    connection.on('NewMessage', (message: ChatMessage) => {
      this.received.next(message);
      this.loadChats();
    });
    connection.onreconnected(() => this.loadChats()); // catches up on what was missed while the line was down

    this.connection = connection;
    connection.start().catch(() => {}); // without the line the chat still works, but needs a refresh to show new messages
  }

  loadChats() {
    this.error.set('');
    this.http.get<Chat[]>('/api/message').subscribe({
      next: (list) => this.chats.set(list),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }

  getConversation(userId: number) {
    return this.http.get<Conversation>(`/api/message/${userId}`);
  }

  // both of these change the list of chats, so it loads again afterwards
  send(userId: number, text: string) {
    return this.http.post<ChatMessage>(`/api/message/${userId}`, { text }).pipe(tap(() => this.loadChats()));
  }

  markAsRead(userId: number) {
    this.http.put(`/api/message/${userId}/read`, {}).subscribe({
      next: () => this.loadChats(),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }
}
