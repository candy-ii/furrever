import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthApi, errorMessage } from '../auth-api';
import { LostFoundApi, LostFoundPost } from '../lost-found-api';

// the page for /profile/:id/lost-found, which lists the missing pets that the user has posted
@Component({
  imports: [RouterLink],
  selector: 'app-my-lost-found-page',
  styleUrl: './my-lost-found-page.css',
  templateUrl: './my-lost-found-page.html',
})
export class MyLostFoundPage implements OnInit {
  protected readonly authApi = inject(AuthApi);
  protected readonly router = inject(Router);
  private readonly lostFoundApi = inject(LostFoundApi);

  protected readonly id = Number(inject(ActivatedRoute).snapshot.paramMap.get('id'));

  protected readonly posts = signal<LostFoundPost[] | null>(null); // null until the backend answers
  protected readonly error = signal('');

  ngOnInit() {
    this.lostFoundApi.getMyPosts().subscribe({
      next: (list) => this.posts.set(list),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }

  // switches between missing and found
  protected toggleStatus(post: LostFoundPost) {
    const status = post.status === 'Missing' ? 'Found' : 'Missing';
    this.lostFoundApi.setStatus(post.id, status).subscribe({
      next: () => this.posts.update((list) => list && list.map((p) => (p.id === post.id ? { ...p, status } : p))),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }

  protected delete(id: number) {
    if (!confirm('Are you sure? This action cannot be undone.')) return;
    this.lostFoundApi.deletePost(id).subscribe({
      next: () => this.posts.update((list) => list && list.filter((p) => p.id !== id)),
      error: (err) => this.error.set(errorMessage(err)),
    });
  }
}
