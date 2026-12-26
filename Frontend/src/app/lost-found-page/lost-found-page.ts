import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { AuthApi, errorMessage } from '../auth-api';
import { LostFoundApi, LostFoundPost } from '../lost-found-api';
import { LostFoundDetails } from '../lost-found-details/lost-found-details';

const BATCH_SIZE = 6; // how many posts load at a time

// the page for /lost-found, which shows every post about a missing pet
@Component({
  imports: [FormsModule, RouterLink, LostFoundDetails],
  selector: 'app-lost-found-page',
  styleUrl: './lost-found-page.css',
  templateUrl: './lost-found-page.html',
})
export class LostFoundPage implements OnInit {
  protected readonly authApi = inject(AuthApi);
  private readonly lostFoundApi = inject(LostFoundApi);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private request?: Subscription; // the batch being fetched, kept so that it can be cancelled

  protected readonly posts = signal<LostFoundPost[]>([]);
  protected readonly loading = signal(false);
  protected readonly done = signal(false); // true once the backend has no more posts to give
  protected readonly error = signal('');

  protected search = ''; // what is typed right now
  private appliedSearch = ''; // the search from the link, which is what the posts are loaded with

  // the link holds the search, so that it survives a refresh or going back, and the posts start over when it changes
  ngOnInit() {
    this.route.queryParams.subscribe((params) => {
      this.search = this.appliedSearch = params['search'] ?? '';
      this.request?.unsubscribe();
      this.posts.set([]);
      this.done.set(false);
      this.loadMore();
    });
  }

  // puts the search in the link, where null leaves it out
  protected apply() {
    this.router.navigate(['/lost-found'], { queryParams: { search: this.search.trim() || null } });
  }

  protected loadMore() {
    this.loading.set(true);
    this.error.set('');
    this.request = this.lostFoundApi.getPosts(this.appliedSearch, this.posts().length, BATCH_SIZE).subscribe({
      next: (batch) => {
        this.posts.update((shown) => [...shown, ...batch]);
        this.done.set(batch.length < BATCH_SIZE); // getting fewer than asked for means the backend ran out
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(errorMessage(err));
        this.loading.set(false);
      },
    });
  }
}
