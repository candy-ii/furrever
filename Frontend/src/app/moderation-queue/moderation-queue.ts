import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { ForumApi } from '../forum-api';
import { ForumReport } from '../forum';

@Component({
  selector: 'app-moderation-queue',
  imports: [RouterLink, DatePipe],
  templateUrl: './moderation-queue.html',
  styleUrl: './moderation-queue.css',
})
export class ModerationQueue implements OnInit {
  private readonly forumApi = inject(ForumApi);

  protected readonly reports = signal<ForumReport[]>([]);
  protected readonly filter = signal<'Pending' | 'All'>('Pending');
  protected readonly statusBanner = signal('');

  protected readonly filteredReports = computed(() => {
    const list = this.reports();
    return this.filter() === 'Pending'
      ? list.filter((r) => r.status === 'Pending')
      : list;
  });

  ngOnInit() {
    this.loadReports();
  }

  loadReports() {
    this.forumApi.getReports().subscribe((list) => this.reports.set(list));
  }

  setFilter(mode: 'Pending' | 'All') {
    this.filter.set(mode);
  }

  dismiss(report: ForumReport) {
    this.forumApi.dismissReport(report.id).subscribe(() => {
      this.flash(`Report #${report.id} dismissed.`);
      this.loadReports();
    });
  }

  deleteContent(report: ForumReport) {
    if (!confirm(`Delete the reported ${report.targetType.toLowerCase()} permanently?`)) return;

    this.forumApi.deleteReportedContent(report.id).subscribe(() => {
      this.flash(`Reported ${report.targetType.toLowerCase()} deleted and report resolved.`);
      this.loadReports();
    });
  }

  private flash(msg: string) {
    this.statusBanner.set(msg);
    setTimeout(() => {
      if (this.statusBanner() === msg) this.statusBanner.set('');
    }, 4000);
  }
}
