import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { AppNotification, ForumReply, ForumReport, ForumThread } from './forum';

// Every call to the forum, reply, report, and notification endpoints lives here.
@Service()
export class ForumApi {
  private readonly http = inject(HttpClient);

  // ─── Threads (FR10) ──────────────────────────────────────────────
  getThreads() {
    return this.http.get<ForumThread[]>('/api/thread');
  }

  getThread(id: number) {
    return this.http.get<ForumThread>(`/api/thread/${id}`);
  }

  createThread(payload: {
    title: string;
    content: string;
    authorName: string;
    category: string;
  }) {
    return this.http.post<ForumThread>('/api/thread', payload);
  }

  updateThread(
    id: number,
    payload: { title: string; content: string; authorName: string; category: string }
  ) {
    return this.http.put(`/api/thread/${id}`, payload);
  }

  deleteThread(id: number) {
    return this.http.delete(`/api/thread/${id}`);
  }

  // ─── Replies (FR11) ──────────────────────────────────────────────
  createReply(payload: {
    forumThreadId: number;
    content: string;
    authorName: string;
  }) {
    return this.http.post<ForumReply>('/api/reply', payload);
  }

  updateReply(id: number, content: string) {
    return this.http.put(`/api/reply/${id}`, { content });
  }

  deleteReply(id: number) {
    return this.http.delete(`/api/reply/${id}`);
  }

  // ─── Reports (FR10 & FR11) ───────────────────────────────────────
  createReport(payload: {
    targetType: 'Thread' | 'Reply';
    targetId: number;
    reporterName: string;
    reason: string;
  }) {
    return this.http.post<ForumReport>('/api/report', payload);
  }

  getReports() {
    return this.http.get<ForumReport[]>('/api/report');
  }

  // ─── Notifications (FR10 & FR11) ─────────────────────────────────
  getNotifications(recipient?: string) {
    const query = recipient ? `?recipient=${encodeURIComponent(recipient)}` : '';
    return this.http.get<AppNotification[]>(`/api/notification${query}`);
  }

  markNotificationRead(id: number) {
    return this.http.put(`/api/notification/${id}/read`, {});
  }

  markAllNotificationsRead(recipient?: string) {
    const query = recipient ? `?recipient=${encodeURIComponent(recipient)}` : '';
    return this.http.put(`/api/notification/read-all${query}`, {});
  }
}
