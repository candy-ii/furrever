import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { ForumApi } from '../forum-api';
import { AdminDashboardSummary } from '../forum';
import { FundraiserApproval } from '../fundraiser-approval/fundraiser-approval';

@Component({
  selector: 'app-admin-dashboard',
  imports: [RouterLink, RouterOutlet, CurrencyPipe, DatePipe],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css',
})
export class AdminDashboard implements OnInit {
  private readonly forumApi = inject(ForumApi);

  protected readonly summary = signal<AdminDashboardSummary | null>(null);

  ngOnInit() {
    this.load();
  }

  private load() {
    this.forumApi.getAdminDashboard().subscribe((data) => this.summary.set(data));
  }

  // runs when the popup opens, so that deciding in it also updates the numbers and the list behind it
  protected watchPopup(popup: FundraiserApproval) {
    popup.decided.subscribe(() => this.load());
  }
}
