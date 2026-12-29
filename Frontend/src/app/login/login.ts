import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthApi, errorMessage } from '../auth-api';

@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-login',
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {
  private readonly authApi = inject(AuthApi);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  // filled in by [(ngModel)] in login.html as the user types
  protected email = '';
  protected password = '';

  // a signal, because it is set later when the backend answers, and signals tell the page to redraw
  protected readonly error = signal('');

  submit() {
    this.authApi.login(this.email, this.password).subscribe({
      // goes to the dashboard for admins, and otherwise back to the page that sent the user here, or to the home page if
      // there wasn't one
      next: (user) =>
        this.router.navigateByUrl(user.isAdmin ? '/admin' : (this.route.snapshot.queryParams['returnUrl'] ?? '/')),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }
}
