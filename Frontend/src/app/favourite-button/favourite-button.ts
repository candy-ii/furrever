import { Component, inject, input } from '@angular/core';
import { Router } from '@angular/router';
import { AuthApi } from '../auth-api';
import { FavouriteApi } from '../favourite-api';
import { Listing } from '../listing-api';

// the like button on a pet, which is used on the listing cards, in the pet's popup and on the favourites page
@Component({
  imports: [],
  selector: 'app-favourite-button',
  styleUrl: './favourite-button.css',
  templateUrl: './favourite-button.html',
})
export class FavouriteButton {
  protected readonly authApi = inject(AuthApi);
  protected readonly favouriteApi = inject(FavouriteApi);
  private readonly router = inject(Router);

  readonly listing = input.required<Listing>();
  readonly explain = input(false); // shows the longer text to logged-in users, which only fits in the popup

  // guests are sent to log in first, with the current link passed along so that they come back to the same place
  protected click() {
    if (this.authApi.currentUser()) this.favouriteApi.toggle(this.listing());
    else this.router.navigate(['/login'], { queryParams: { returnUrl: this.router.url } });
  }
}
