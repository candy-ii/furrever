import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Params, Router, RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { AuthApi, errorMessage } from '../auth-api';
import { Fundraiser, FundraiserApi } from '../fundraiser-api';

const BATCH_SIZE = 6; // how many fundraisers load at a time

// the page for /fundraisers, which lists the fundraisers that people can donate to
@Component({
  imports: [CurrencyPipe, FormsModule, RouterLink],
  selector: 'app-donation-page',
  styleUrl: './donation-page.css',
  templateUrl: './donation-page.html',
})
export class DonationPage implements OnInit {
  protected readonly authApi = inject(AuthApi);
  private readonly fundraiserApi = inject(FundraiserApi);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private request?: Subscription; // the batch being fetched, kept so that it can be cancelled

  protected readonly fundraisers = signal<Fundraiser[]>([]);
  protected readonly loading = signal(false);
  protected readonly done = signal(false); // true once the backend has no more fundraisers to give
  protected readonly error = signal('');

  // what is typed and picked right now, where an empty one means any, or the newest first for sort
  protected values = { search: '', species: '', sort: '' };
  private filters: Params = {}; // the same choices, but from the link, which is what the list is loaded with

  // the link holds the choices, so that they survive a refresh or going back, and the list starts over when they change
  ngOnInit() {
    this.route.queryParams.subscribe((params) => {
      this.values = { search: params['search'] ?? '', species: params['species'] ?? '', sort: params['sort'] ?? '' };
      this.filters = params;
      this.request?.unsubscribe();
      this.fundraisers.set([]);
      this.done.set(false);
      this.loadMore();
    });
  }

  // puts the choices in the link, where null leaves one out
  protected apply() {
    this.router.navigate(['/fundraisers'], {
      queryParams: {
        search: this.values.search.trim() || null,
        species: this.values.species || null,
        sort: this.values.sort || null,
      },
    });
  }

  protected loadMore() {
    this.loading.set(true);
    this.error.set('');
    this.request = this.fundraiserApi.getFundraisers(this.fundraisers().length, BATCH_SIZE, this.filters).subscribe({
      next: (batch) => {
        this.fundraisers.update((shown) => [...shown, ...batch]);
        this.done.set(batch.length < BATCH_SIZE); // getting fewer than asked for means the backend ran out
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(errorMessage(err));
        this.loading.set(false);
      },
    });
  }
}
