import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthApi, errorMessage } from '../auth-api';
import { FundraiserApi, MyDonation } from '../fundraiser-api';

// the page for /profile/:id/donations, which lists every donation the user has made, even to closed fundraisers
@Component({
  imports: [CurrencyPipe, DatePipe, RouterLink],
  selector: 'app-my-donations-page',
  styleUrl: './my-donations-page.css',
  templateUrl: './my-donations-page.html',
})
export class MyDonationsPage implements OnInit {
  protected readonly authApi = inject(AuthApi);
  protected readonly router = inject(Router);
  private readonly fundraiserApi = inject(FundraiserApi);

  protected readonly id = Number(inject(ActivatedRoute).snapshot.paramMap.get('id'));

  protected readonly donations = signal<MyDonation[] | null>(null); // null until the backend answers
  protected readonly error = signal('');

  ngOnInit() {
    this.fundraiserApi.getMyDonations().subscribe({
      next: (list) => this.donations.set(list),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }
}
