import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthApi } from '../auth-api';
import { FavouriteApi } from '../favourite-api';
import { FavouriteButton } from '../favourite-button/favourite-button';

// the page for /profile/:id/favourites, which looks like the listings page but only has the user's favourites
@Component({
  imports: [RouterLink, FavouriteButton],
  selector: 'app-favourites-page',
  styleUrl: './favourites-page.css',
  templateUrl: './favourites-page.html',
})
export class FavouritesPage implements OnInit {
  protected readonly authApi = inject(AuthApi);
  protected readonly favouriteApi = inject(FavouriteApi);
  protected readonly router = inject(Router);

  protected readonly id = Number(inject(ActivatedRoute).snapshot.paramMap.get('id'));

  // loads again each time the page opens, since a pet may have been adopted in the meantime
  ngOnInit() {
    if (this.authApi.currentUser()) this.favouriteApi.load();
  }
}
