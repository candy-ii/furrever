import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthApi, errorMessage } from '../auth-api';
import { FundraiserApi, FundraiserInput } from '../fundraiser-api';

// the page for /fundraisers/new, which works like the form for pet listings
@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-fundraiser-form',
  styleUrl: './fundraiser-form.css',
  templateUrl: './fundraiser-form.html',
})
export class FundraiserForm {
  protected readonly authApi = inject(AuthApi);
  protected readonly router = inject(Router);
  private readonly fundraiserApi = inject(FundraiserApi);

  protected form: FundraiserInput = {
    petName: '',
    species: null,
    otherSpecies: '',
    goalAmount: null,
    description: '',
    photoUrls: [],
  };
  protected photoLinks = ['']; // one entry per photo link box, where empty ones are left out when saving
  protected readonly error = signal('');
  protected readonly triedToSave = signal(false); // keeps the form from showing errors before save is clicked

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

  protected invalidGoal() {
    return this.triedToSave() && !(this.form.goalAmount !== null && this.form.goalAmount >= 1);
  }

  // opens the new fundraiser's page afterwards
  protected save() {
    this.triedToSave.set(true);
    this.error.set('');

    const required = [this.form.petName, this.form.species, this.form.description, this.photoLinks.join('')];
    if (this.form.species === 'Other') required.push(this.form.otherSpecies);
    if (required.some((value) => this.missing(value)) || this.invalidGoal()) return;

    const photoUrls = this.photoLinks.map((link) => link.trim()).filter((link) => link !== '');
    this.fundraiserApi.createFundraiser({ ...this.form, photoUrls }).subscribe({
      next: (fundraiser) => this.router.navigate(['/fundraisers', fundraiser.id]),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }
}
