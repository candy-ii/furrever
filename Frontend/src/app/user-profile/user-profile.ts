import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthApi, Profile, PublicProfile, errorMessage } from '../auth-api';

// the page for /profile/:id, which shows the full profile when it is your own, and the public one when it is someone else's
@Component({
  imports: [RouterLink],
  selector: 'app-user-profile',
  styleUrl: './user-profile.css',
  templateUrl: './user-profile.html',
})
export class UserProfile implements OnInit {
  private readonly authApi = inject(AuthApi);
  protected readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  // only one of these is filled at a time, depending on what the backend answered
  protected readonly ownProfile = signal<Profile | null>(null);
  protected readonly publicProfile = signal<PublicProfile | null>(null);
  protected readonly message = signal('');
  protected readonly loginNeeded = signal(false);
  protected readonly privateId = signal<number | null>(null); // the user's id when their profile is private, who can still be messaged

  // listens to the :id in the url instead of reading it once, because going from one profile
  // to another reuses this same page and only changes the id
  ngOnInit() {
    this.route.paramMap.subscribe((params) => this.load(Number(params.get('id'))));
  }

  private load(id: number) {
    this.ownProfile.set(null);
    this.publicProfile.set(null);
    this.message.set('');
    this.loginNeeded.set(false);
    this.privateId.set(null);

    this.authApi.getProfileById(id).subscribe({
      // only the full profile has an email, which is how the two kinds are told apart
      next: (p) => ('email' in p ? this.ownProfile.set(p) : this.publicProfile.set(p)),
      error: (err) => {
        if (err.status === 401) {
          this.message.set('This profile is private.');
          this.loginNeeded.set(true);
        } else if (err.status === 403) {
          this.message.set('This profile is private.');
          this.privateId.set(id);
        } else {
          this.message.set(errorMessage(err));
        }
      },
    });
  }
}
