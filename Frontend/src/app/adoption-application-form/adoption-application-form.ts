import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthApi, Profile, errorMessage } from '../auth-api';
import { ListingApi, Listing } from '../listing-api';

// the page for /listings/:id/apply, where the user only ticks two boxes, since everything else comes from their profile
@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-adoption-application-form',
  styleUrl: './adoption-application-form.css',
  templateUrl: './adoption-application-form.html',
})
export class AdoptionApplicationForm implements OnInit {
  protected readonly authApi = inject(AuthApi);
  protected readonly router = inject(Router);
  private readonly listingApi = inject(ListingApi);

  protected readonly id = Number(inject(ActivatedRoute).snapshot.paramMap.get('id'));

  // both stay null until the backend answers
  protected readonly listing = signal<Listing | null>(null);
  protected readonly profile = signal<Profile | null>(null);
  protected readonly error = signal('');

  protected agreedToShare = false;
  protected agreedToCare = false;
  protected readonly triedToApply = signal(false); // keeps the red text from showing before apply is clicked

  ngOnInit() {
    this.listingApi.getListing(this.id).subscribe({
      next: (listing) => this.listing.set(listing),
      error: (err) => this.error.set(errorMessage(err)),
    });
    this.authApi.getProfile().subscribe({
      next: (profile) => this.profile.set(profile),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }

  // counts full years, taking one off when this year's birthday hasn't happened yet, like AgeOf in ProfileController
  protected ageOf(dateOfBirth: string) {
    const [year, month, day] = dateOfBirth.split('-').map(Number);
    const today = new Date();
    const thisMonth = today.getMonth() + 1; // getMonth counts from 0
    const hadBirthday = thisMonth > month || (thisMonth === month && today.getDate() >= day);
    return today.getFullYear() - year - (hadBirthday ? 0 : 1);
  }

  protected apply() {
    this.triedToApply.set(true);
  }
}
