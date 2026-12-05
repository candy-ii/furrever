import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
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

  submit() {
    this.authApi.signup(this.form).subscribe({
      next: () => this.router.navigate(['/']),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }
}
