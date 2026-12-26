import { Service, effect, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { AuthApi, errorMessage } from './auth-api';
import { Listing } from './listing-api';

// every call to the backend about favourites lives here, and it also remembers the user's favourites, so that every
// like button and the favourites page always agree
@Service()
export class FavouriteApi {
  private readonly http = inject(HttpClient);
  private readonly authApi = inject(AuthApi);

  // null until they have loaded, and for guests
  readonly favourites = signal<Listing[] | null>(null);
  readonly error = signal('');

  constructor() {
    // loads again whenever someone logs in, and forgets the list when they log out
    effect(() => {
      if (this.authApi.currentUser()) this.load();
      else this.favourites.set(null);
    });
  }

  load() {
    this.error.set('');
    this.http.get<Listing[]>('/api/favourite').subscribe({
      next: (list) => this.favourites.set(list),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }

  isFavourite(listingId: number) {
    return this.favourites()?.some((l) => l.id === listingId) ?? false;
  }

  // adds the pet when it isn't a favourite yet, and removes it when it is
  toggle(listing: Listing) {
    const remove = this.isFavourite(listing.id);
    const url = `/api/favourite/${listing.id}`;
    (remove ? this.http.delete(url) : this.http.put(url, {})).subscribe({
      next: () =>
        this.favourites.update((list) => {
          const others = (list ?? []).filter((l) => l.id !== listing.id);
          return remove ? others : [listing, ...others];
        }),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }
}
