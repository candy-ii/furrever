import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import {
  AdminDashboardSummary,
  AppNotification,
  ForumCategory,
  ForumReply,
  ForumReport,
  ForumThread,
} from './forum';

// Every call to the forum, category, reply, report, notification, and admin dashboard endpoints lives here.
@Service()
export class ForumApi {
  private readonly http = inject(HttpClient);

  // ─── Categories (FR19) ───────────────────────────────────────────
  getCategories() {
    return this.http.get<ForumCategory[]>('/api/category');
  }

  createCategory(payload: { name: string; description: string }) {
    return this.http.post<ForumCategory>('/api/category', payload);
  }

  deleteCategory(id: number) {
    return this.http.delete(`/api/category/${id}`);
  }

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

  // ─── Reports & Moderation (FR10, FR11, FR19) ─────────────────────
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

  dismissReport(id: number) {
    return this.http.put(`/api/report/${id}/dismiss`, {});
  }

  deleteReportedContent(id: number) {
    return this.http.delete(`/api/report/${id}/content`);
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

  // ─── Admin Dashboard (FR20) ──────────────────────────────────────
  getAdminDashboard() {
    return this.http.get<AdminDashboardSummary>('/api/admindashboard');
  }
}
