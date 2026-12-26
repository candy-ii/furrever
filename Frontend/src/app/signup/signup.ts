import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthApi, SignupData, errorMessage } from '../auth-api';

@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-signup',
  styleUrl: './signup.css',
  templateUrl: './signup.html',
})
export class Signup {
  private readonly authApi = inject(AuthApi);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  // one object holding every field, which signup.html fills in through [(ngModel)]="form.email" and so on
  protected form: SignupData = {
    email: '',
    password: '',
    firstName: '',
    lastName: '',
    dateOfBirth: '',
    city: '',
    state: '',
    country: '',
  };

  protected readonly error = signal('');
  protected readonly triedToSubmit = signal(false); // keeps the form from showing errors before sign up is clicked

  // whether to show "This field is required." next to a field
  protected missing(value: string) {
    return this.triedToSubmit() && !value.trim();
  }

  submit() {
    this.triedToSubmit.set(true);
    this.error.set('');
    if (Object.values(this.form).some((value) => this.missing(value))) return;

    this.authApi.signup(this.form).subscribe({
      // goes back to the page that sent the user here, or to the home page if there wasn't one
      next: () => this.router.navigateByUrl(this.route.snapshot.queryParams['returnUrl'] ?? '/'),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }
}
