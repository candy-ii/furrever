import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ForumApi } from '../forum-api';
import { ForumReply, ForumThread } from '../forum';
import { UserSession } from '../user-session';

@Component({
  selector: 'app-thread-page',
  imports: [RouterLink, DatePipe, FormsModule],
  templateUrl: './thread-page.html',
  styleUrl: './thread-page.css',
})
export class ThreadPage implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly forumApi = inject(ForumApi);
  protected readonly session = inject(UserSession);

  protected readonly thread = signal<ForumThread | null>(null);
  protected readonly statusBanner = signal('');

  // Reply form state (FR11)
  protected replyContent = '';
  protected readonly submittingReply = signal(false);

  // Inline reply editing state (FR11)
  protected editingReplyId = signal<number | null>(null);
  protected editingReplyText = '';

  // Report form modal state (FR10 & FR11)
  protected readonly reportTarget = signal<{
    type: 'Thread' | 'Reply';
    id: number;
    label: string;
  } | null>(null);
  protected reportReason = '';
  protected readonly submittingReport = signal(false);

  ngOnInit() {
    this.route.paramMap.subscribe((params) => {
      const id = Number(params.get('id'));
      if (id) this.loadThread(id);
    });
  }

  loadThread(id: number) {
    this.forumApi.getThread(id).subscribe((t) => this.thread.set(t));
  }

  canManage(authorName: string): boolean {
    const user = this.session.currentUser().toLowerCase();
    return user === authorName.toLowerCase() || user === 'admin';
  }

  deleteThread() {
    const t = this.thread();
    if (!t || !confirm('Delete this thread and all its replies?')) return;

    this.forumApi.deleteThread(t.id).subscribe(() => {
      this.router.navigate(['/forum']);
    });
  }

  // ─── Replies (FR11) ───────────────────────────────────────────────

  submitReply() {
    const t = this.thread();
    if (!t || !this.replyContent.trim()) return;

    this.submittingReply.set(true);
    this.forumApi
      .createReply({
        forumThreadId: t.id,
        content: this.replyContent,
        authorName: this.session.currentUser(),
      })
      .subscribe({
        next: () => {
          this.replyContent = '';
          this.submittingReply.set(false);
          this.loadThread(t.id);
          if (this.session.currentUser().toLowerCase() !== t.authorName.toLowerCase()) {
            this.flash(`Reply posted — notification sent to ${t.authorName}.`);
          } else {
            this.flash('Reply posted.');
          }
        },
        error: () => this.submittingReply.set(false),
      });
  }

  startEditReply(reply: ForumReply) {
    this.editingReplyId.set(reply.id);
    this.editingReplyText = reply.content;
  }

  cancelEditReply() {
    this.editingReplyId.set(null);
    this.editingReplyText = '';
  }

  saveReplyEdit(replyId: number) {
    const t = this.thread();
    if (!t || !this.editingReplyText.trim()) return;

    this.forumApi.updateReply(replyId, this.editingReplyText).subscribe(() => {
      this.editingReplyId.set(null);
      this.editingReplyText = '';
      this.loadThread(t.id);
    });
  }

  deleteReply(replyId: number) {
    const t = this.thread();
    if (!t || !confirm('Delete this reply?')) return;

    this.forumApi.deleteReply(replyId).subscribe(() => {
      this.loadThread(t.id);
    });
  }

  // ─── Reports (FR10 & FR11) ───────────────────────────────────────

  openReport(type: 'Thread' | 'Reply', id: number, label: string) {
    this.reportTarget.set({ type, id, label });
    this.reportReason = '';
  }

  closeReport() {
    this.reportTarget.set(null);
    this.reportReason = '';
  }

  submitReport() {
    const target = this.reportTarget();
    if (!target || !this.reportReason.trim()) return;

    this.submittingReport.set(true);
    this.forumApi
      .createReport({
        targetType: target.type,
        targetId: target.id,
        reporterName: this.session.currentUser(),
        reason: this.reportReason,
      })
      .subscribe({
        next: () => {
          this.submittingReport.set(false);
          this.closeReport();
          this.flash(`${target.type} reported. Admin has been notified.`);
        },
        error: () => this.submittingReport.set(false),
      });
  }

  private flash(msg: string) {
    this.statusBanner.set(msg);
    setTimeout(() => {
      if (this.statusBanner() === msg) this.statusBanner.set('');
    }, 4000);
  }
}
