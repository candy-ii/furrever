import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ForumApi } from '../forum-api';
import { ForumReply, ForumThread } from '../forum';
import { AuthApi, errorMessage } from '../auth-api';

@Component({
  selector: 'app-thread-page',
  imports: [RouterLink, DatePipe, FormsModule],
  templateUrl: './thread-page.html',
  styleUrl: './thread-page.css',
})
export class ThreadPage implements OnInit {
  private readonly route = inject(ActivatedRoute);
  protected readonly router = inject(Router);
  private readonly forumApi = inject(ForumApi);
  protected readonly authApi = inject(AuthApi);

  protected readonly thread = signal<ForumThread | null>(null);
  protected readonly message = signal(''); // why the thread can't be shown, such as when it was deleted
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
      this.thread.set(null);
      this.message.set('');
      this.loadThread(Number(params.get('id')) || 0); // 0 when the link has text instead of a number, which finds nothing
    });
  }

  loadThread(id: number) {
    this.forumApi.getThread(id).subscribe({
      next: (t) => this.thread.set(t),
      error: (err) => this.message.set(errorMessage(err)),
    });
  }

  canManage(authorId: number): boolean {
    return this.authApi.currentUser()?.id === authorId;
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
      })
      .subscribe({
        next: () => {
          this.replyContent = '';
          this.submittingReply.set(false);
          this.loadThread(t.id);
          if (this.authApi.currentUser()?.id !== t.authorId) {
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
        reason: this.reportReason,
      })
      .subscribe({
        next: () => {
          this.submittingReport.set(false);
          this.closeReport();
          this.flash(`${target.type} reported.`);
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
