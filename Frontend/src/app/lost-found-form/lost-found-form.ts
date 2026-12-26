import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthApi, errorMessage } from '../auth-api';
import { LostFoundApi, LostFoundInput } from '../lost-found-api';

// the page for /lost-found/new, which works like the form for pet listings
@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-lost-found-form',
  styleUrl: './lost-found-form.css',
  templateUrl: './lost-found-form.html',
})
export class LostFoundForm implements OnInit {
  protected readonly authApi = inject(AuthApi);
  protected readonly router = inject(Router);
  private readonly lostFoundApi = inject(LostFoundApi);

  // starts as null until the profile has loaded, since the location is filled in from it
  protected readonly form = signal<LostFoundInput | null>(null);
  protected readonly today = new Date().toLocaleDateString('en-CA'); // as "YYYY-MM-DD", which is what the date box uses
  protected photoLinks = ['']; // one entry per photo link box, where empty ones are left out when saving
  protected readonly error = signal('');
  protected readonly triedToSave = signal(false); // keeps the form from showing errors before save is clicked

  ngOnInit() {
    this.authApi.getProfile().subscribe({
      next: ({ city, state, country }) =>
        this.form.set({ petName: '', description: '', photoUrls: [], city, state, country, lastSeen: '' }),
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
  protected missing(value: string) {
    return this.triedToSave() && !value.trim();
  }

  // goes to the page with all the posts afterwards, where the new one is first
  protected save() {
    this.triedToSave.set(true);
    this.error.set('');

    const form = this.form()!;
    const required = [form.petName, form.description, form.city, form.state, form.country, form.lastSeen, this.photoLinks.join('')];
    if (required.some((value) => this.missing(value)) || form.lastSeen > this.today) return;

    const photoUrls = this.photoLinks.map((link) => link.trim()).filter((link) => link !== '');
    this.lostFoundApi.createPost({ ...form, photoUrls }).subscribe({
      next: () => this.router.navigate(['/lost-found']),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }
}
