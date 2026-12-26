import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthApi, errorMessage } from '../auth-api';
import { ListingApi, ListingInput } from '../listing-api';

// one form for both /listings/new and /listings/:id/edit, where having an id means that it is editing
@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-adoption-listing-form',
  styleUrl: './adoption-listing-form.css',
  templateUrl: './adoption-listing-form.html',
})
export class AdoptionListingForm implements OnInit {
  // protected rather than private, so that the html can read them
  protected readonly authApi = inject(AuthApi);
  protected readonly router = inject(Router);
  private readonly listingApi = inject(ListingApi);

  protected readonly id = inject(ActivatedRoute).snapshot.paramMap.get('id'); // null when creating
  protected readonly ownerId = signal<number | null>(null); // stays null when creating

  // starts as null until it is known what to fill the form with
  protected readonly form = signal<ListingInput | null>(null);
  protected photoLinks = ['']; // one entry per photo link box, where empty ones are left out when saving
  protected readonly error = signal('');
  protected readonly triedToSave = signal(false); // keeps the form from showing errors before save is clicked

  // starts empty when creating, and with the listing's current details when editing
  ngOnInit() {
    if (this.id === null) {
      this.form.set({
        kind: 'Adoption',
        petName: '',
        species: null,
        otherSpecies: '',
        breed: '',
        sex: null,
        ageGroup: null,
        age: '',
        description: '',
        diet: '',
        photoUrls: [],
        extraInfo: '',
      });
      return;
    }

    this.listingApi.getListing(Number(this.id)).subscribe({
      next: (listing) => {
        this.ownerId.set(listing.ownerId);
        this.photoLinks = [...listing.photoUrls];
        this.form.set({ ...listing });
      },
      error: (err) => this.error.set(errorMessage(err)),
    });
  }

  protected addPhoto() {
    this.photoLinks.push('');
  }

  // the first box is only emptied instead of removed, so that there is always a box for a photo link
  protected removePhoto(index: number) {
    if (index === 0) this.photoLinks[0] = '';
    else this.photoLinks.splice(index, 1);
  }

  // swaps a photo link with the one above it (step is -1) or below it (step is 1)
  protected movePhoto(index: number, step: number) {
    const link = this.photoLinks[index];
    this.photoLinks[index] = this.photoLinks[index + step];
    this.photoLinks[index + step] = link;
  }

  // whether to show "This field is required." next to a field
  protected missing(value: string | null) {
    return this.triedToSave() && !value?.trim();
  }

  // opens the saved pet's popup afterwards, where preserve keeps the search and filters in the link
  protected save() {
    this.triedToSave.set(true);
    this.error.set('');

    const form = this.form()!;
    const required = [form.petName, form.species, form.sex, form.ageGroup, form.diet, this.photoLinks.join('')];
    if (form.species === 'Other') required.push(form.otherSpecies);
    if (required.some((value) => this.missing(value))) return;

    const data: ListingInput = {
      ...form,
      photoUrls: this.photoLinks.map((link) => link.trim()).filter((link) => link !== ''),
    };
    const request =
      this.id === null
        ? this.listingApi.createListing(data)
        : this.listingApi.updateListing(Number(this.id), data);

    request.subscribe({
      next: (listing) => this.router.navigate(['/listings', listing.id], { queryParamsHandling: 'preserve' }),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }
}
