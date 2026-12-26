import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { ForumApi } from '../forum-api';
import { AdminDashboardSummary } from '../forum';

@Component({
  selector: 'app-admin-dashboard',
  imports: [RouterLink, DatePipe],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css',
})
export class AdminDashboard implements OnInit {
  private readonly forumApi = inject(ForumApi);

  protected readonly summary = signal<AdminDashboardSummary | null>(null);

  ngOnInit() {
    this.forumApi.getAdminDashboard().subscribe((data) => this.summary.set(data));
  }
}
