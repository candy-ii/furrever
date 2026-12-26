import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ActivatedRoute, Router, RouterLink, RouterOutlet } from '@angular/router';
import { AuthApi, errorMessage } from '../auth-api';
import { ListingApi, Listing } from '../listing-api';
import { ApplicationApi, ReceivedApplication } from '../application-api';
import { ApplicationDetails } from '../application-details/application-details';

// the page for /profile/:id/listings, which lists the user's own pets with everyone who applied for them
@Component({
  imports: [DatePipe, RouterLink, RouterOutlet],
  selector: 'app-my-listings-page',
  styleUrl: './my-listings-page.css',
  templateUrl: './my-listings-page.html',
})
export class MyListingsPage implements OnInit {
  protected readonly authApi = inject(AuthApi);
  protected readonly router = inject(Router);
  private readonly listingApi = inject(ListingApi);
  private readonly applicationApi = inject(ApplicationApi);

  protected readonly id = Number(inject(ActivatedRoute).snapshot.paramMap.get('id'));

  // both stay null until the backend answers
  protected readonly listings = signal<Listing[] | null>(null);
  protected readonly applications = signal<ReceivedApplication[] | null>(null);
  protected readonly error = signal('');

  ngOnInit() {
    this.listingApi.getMyListings().subscribe({
      next: (list) => this.listings.set(list),
      error: (err) => this.error.set(errorMessage(err)),
    });
    this.applicationApi.getReceived().subscribe({
      next: (list) => this.applications.set(list),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }

  protected applicationsFor(listingId: number) {
    return this.applications()?.filter((a) => a.listingId === listingId) ?? [];
  }

  // switches between available and adopted
  protected toggleStatus(listing: Listing) {
    const status = listing.status === 'Available' ? 'Adopted' : 'Available';
    this.listingApi.setStatus(listing.id, status).subscribe({
      next: () =>
        this.listings.update((list) => list && list.map((l) => (l.id === listing.id ? { ...l, status } : l))),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }

  protected deleteListing(listing: Listing) {
    if (!confirm(`Delete ${listing.petName}'s listing and all its applications? This cannot be undone.`)) return;
    this.listingApi.deleteListing(listing.id).subscribe({
      next: () => this.listings.update((list) => list && list.filter((l) => l.id !== listing.id)),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }

  // runs when the popup opens, so that deciding in it also updates the row behind it, or removes the row after rejecting
  protected watchPopup(popup: ApplicationDetails) {
    popup.decided.subscribe(({ id, status }) =>
      this.applications.update(
        (list) =>
          list &&
          (status
            ? list.map((a) => (a.id === id ? { ...a, status } : a))
            : list.filter((a) => a.id !== id)),
      ),
    );
  }
}
