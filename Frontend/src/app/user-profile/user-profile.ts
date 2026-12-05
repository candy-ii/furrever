import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { AuthApi, Profile, PublicProfile, errorMessage } from '../auth-api';

@Component({
  imports: [RouterLink],
  selector: 'app-user-profile',
  styleUrl: './user-profile.css',
  templateUrl: './user-profile.html',
})
export class UserProfile implements OnInit {
  private readonly authApi = inject(AuthApi);
  private readonly route = inject(ActivatedRoute);

  // only one of these is filled at a time, depending on what the backend answered
  protected readonly ownProfile = signal<Profile | null>(null);
  protected readonly publicProfile = signal<PublicProfile | null>(null);
  protected readonly message = signal('');
  protected readonly loginNeeded = signal(false);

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

    this.authApi.getProfileById(id).subscribe({
      // only the full profile has an email, which is how the two kinds are told apart
      next: (p) => ('email' in p ? this.ownProfile.set(p) : this.publicProfile.set(p)),
      error: (err) => {
        if (err.status === 401) {
          this.message.set('This profile is private.');
          this.loginNeeded.set(true);
        } else if (err.status === 403) {
          this.message.set('This profile is private.');
        } else {
          this.message.set(errorMessage(err));
        }
      },
    });
  }
}
