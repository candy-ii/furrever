import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthApi, errorMessage } from '../auth-api';
import { Fundraiser, FundraiserApi } from '../fundraiser-api';

// the page for /profile/:id/fundraisers, which lists the fundraisers that the user has created
@Component({
  imports: [CurrencyPipe, RouterLink],
  selector: 'app-my-fundraisers-page',
  styleUrl: './my-fundraisers-page.css',
  templateUrl: './my-fundraisers-page.html',
})
export class MyFundraisersPage implements OnInit {
  protected readonly authApi = inject(AuthApi);
  protected readonly router = inject(Router);
  private readonly fundraiserApi = inject(FundraiserApi);

  protected readonly id = Number(inject(ActivatedRoute).snapshot.paramMap.get('id'));

  protected readonly fundraisers = signal<Fundraiser[] | null>(null); // null until the backend answers
  protected readonly error = signal('');

  ngOnInit() {
    this.fundraiserApi.getMyFundraisers().subscribe({
      next: (list) => this.fundraisers.set(list),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }

  protected stateOf(f: Fundraiser) {
    if (f.status === 'Rejected') return 'Rejected';
    if (!f.isOpen) return 'Closed';
    return f.status === 'Pending' ? 'Pending' : 'Open';
  }

  // rounded down, so that it only says 100% once the goal is really met, and it goes above 100 after that
  protected percentOf(f: Fundraiser) {
    return Math.floor((f.amountRaised / f.goalAmount) * 100);
  }

  protected close(id: number) {
    if (!confirm("Are you sure? You can't undo this, and you'll have to make a new fundraiser if you close it!")) return;
    this.fundraiserApi.closeFundraiser(id).subscribe({
      next: () =>
        this.fundraisers.update((list) => list && list.map((f) => (f.id === id ? { ...f, isOpen: false } : f))),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }

  protected delete(id: number) {
    if (!confirm('Are you sure? This action cannot be undone.')) return;
    this.fundraiserApi.deleteFundraiser(id).subscribe({
      next: () => this.fundraisers.update((list) => list && list.filter((f) => f.id !== id)),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }
}
