import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { ActivatedRoute, Router, RouterLink, RouterOutlet } from '@angular/router';
import { AuthApi, errorMessage } from '../auth-api';
import { FundraiserApi, FundraiserPage } from '../fundraiser-api';
import { DonationCheckout } from '../donation-checkout/donation-checkout';

// the page for /fundraisers/:id, where the donation popup opens on top of it
@Component({
  imports: [CurrencyPipe, DatePipe, RouterLink, RouterOutlet],
  selector: 'app-fundraiser-details',
  styleUrl: './fundraiser-details.css',
  templateUrl: './fundraiser-details.html',
})
export class FundraiserDetails implements OnInit {
  protected readonly authApi = inject(AuthApi);
  private readonly fundraiserApi = inject(FundraiserApi);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  protected readonly page = signal<FundraiserPage | null>(null);
  protected readonly message = signal('');
  protected readonly photoIndex = signal(0); // which of the photos is showing, where 0 is the first

  // listens to the :id in the url, because going from one fundraiser to another, such as from a notification, reuses this
  // same page
  ngOnInit() {
    this.route.paramMap.subscribe((params) => {
      this.page.set(null);
      this.photoIndex.set(0);
      this.load(Number(params.get('id')));
    });
  }

  private load(id: number) {
    this.message.set('');
    this.fundraiserApi.getFundraiser(id).subscribe({
      next: (page) => this.page.set(page),
      error: (err) => this.message.set(errorMessage(err)),
    });
  }

  // step is 1 for the next photo and -1 for the previous one, and % (the remainder) wraps around at both ends
  protected movePhoto(step: number, count: number) {
    this.photoIndex.update((i) => (i + step + count) % count);
  }

  protected close(id: number) {
    if (!confirm("Are you sure? You can't undo this, and you'll have to make a new fundraiser if you close it!")) return;
    this.fundraiserApi.closeFundraiser(id).subscribe({
      next: () => this.load(id),
      error: (err) => this.message.set(errorMessage(err)),
    });
  }

  protected delete(id: number) {
    if (!confirm('Are you sure? This action cannot be undone.')) return;
    this.fundraiserApi.deleteFundraiser(id).subscribe({
      next: () => this.router.navigate(['/fundraisers']),
      error: (err) => this.message.set(errorMessage(err)),
    });
  }

  // runs when the popup opens, so that donating in it also updates the total and the latest donations behind it
  protected watchPopup(popup: DonationCheckout) {
    popup.donated.subscribe(() => this.load(this.page()!.fundraiser.id));
  }
}
