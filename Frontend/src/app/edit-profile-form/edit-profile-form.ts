import { Component, OnInit, inject, signal } from '@angular/core';
import { Location } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthApi, Profile, ProfileUpdate, errorMessage } from '../auth-api';

@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-edit-profile-form',
  styleUrl: './edit-profile-form.css',
  templateUrl: './edit-profile-form.html',
})
export class EditProfileForm implements OnInit {
  private readonly authApi = inject(AuthApi);
  private readonly router = inject(Router);
  protected readonly location = inject(Location); // goes back to the page that was open before this one

  protected readonly notLoggedIn = signal(false);

  // section 1: profile info, which starts as null until the current profile has loaded
  protected readonly form = signal<ProfileUpdate | null>(null);
  protected animalTypesText = ''; // typed as "Dog, Cat" and turned into a list when saving
  protected readonly infoMessage = signal('');
  protected readonly infoError = signal('');
  protected readonly triedToSave = signal(false); // keeps the form from showing errors before save is clicked

  // section 2: password
  protected passwordForm = { currentPassword: '', newPassword: '' };
  protected readonly passwordMessage = signal('');
  protected readonly passwordError = signal('');

  // section 3: delete account
  protected deletePassword = '';
  protected readonly deleteError = signal('');

  ngOnInit() {
    this.authApi.getProfile().subscribe({
      next: (p) => this.fillForm(p),
      error: (err) => (err.status === 401 ? this.notLoggedIn.set(true) : this.infoError.set(errorMessage(err))),
    });
  }

  // fills the form with the current profile, so that the user only changes what they want to
  private fillForm(p: Profile) {
    this.animalTypesText = p.animalTypes.join(', ');
    this.form.set({ ...p, currentPassword: '' });
  }

  // whether to show "This field is required." next to a field
  protected missing(value: string) {
    return this.triedToSave() && !value.trim();
  }

  saveInfo() {
    this.triedToSave.set(true);
    this.infoMessage.set('');
    this.infoError.set('');

    const form = this.form()!;
    const required = [form.email, form.firstName, form.lastName, form.dateOfBirth, form.city, form.state, form.country];
    if (required.some((value) => this.missing(value))) return;

    const data: ProfileUpdate = {
      ...form,
      animalTypes: this.animalTypesText
        .split(',')
        .map((type) => type.trim())
        .filter((type) => type !== ''),
    };
    this.authApi.updateProfile(data).subscribe({
      next: (p) => {
        this.fillForm(p); // also empties the password box
        this.infoMessage.set('Profile saved.');
      },
      error: (err) => this.infoError.set(errorMessage(err)),
    });
  }

  changePassword() {
    this.passwordMessage.set('');
    this.passwordError.set('');
    this.authApi.changePassword(this.passwordForm.currentPassword, this.passwordForm.newPassword).subscribe({
      next: () => {
        this.passwordMessage.set('Password changed.');
        this.passwordForm = { currentPassword: '', newPassword: '' };
      },
      error: (err) => this.passwordError.set(errorMessage(err)),
    });
  }

  deleteAccount() {
    if (!confirm('Delete your account? This cannot be undone.')) return;
    this.authApi.deleteAccount(this.deletePassword).subscribe({
      next: () => this.router.navigate(['/']),
      error: (err) => this.deleteError.set(errorMessage(err)),
    });
  }
}
