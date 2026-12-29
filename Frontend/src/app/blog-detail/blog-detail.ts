import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { BlogApi } from '../blog-api';
import { BlogPost } from '../blog-post';
import { AuthApi, errorMessage } from '../auth-api';

@Component({
  selector: 'app-blog-detail',
  imports: [RouterLink, DatePipe],
  templateUrl: './blog-detail.html',
  styleUrl: './blog-detail.css',
})
export class BlogDetail implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly blogApi = inject(BlogApi);
  protected readonly authApi = inject(AuthApi);

  protected readonly post = signal<BlogPost | null>(null);
  protected readonly message = signal(''); // why the post can't be shown, such as when it was deleted
  protected readonly liked = signal(false);

  ngOnInit() {
    const id = Number(this.route.snapshot.paramMap.get('id')) || 0; // 0 when the link has text instead of a number, which finds nothing
    this.blogApi.getById(id).subscribe({
      next: (post) => {
        this.post.set(post);

        // shows the heart as red again when this browser has already liked the post
        const userId = localStorage.getItem('furrever_user_id');
        this.liked.set(!!post.reactions?.some((r) => r.userId === userId));
      },
      error: (err) => this.message.set(errorMessage(err)),
    });
  }

  toggleLike() {
    const p = this.post();
    if (!p) return;

    // a random id for this browser instead of the user's own, since guests can like posts too
    const userId = localStorage.getItem('furrever_user_id') ?? this.generateUserId();

    this.blogApi.react(p.id, userId).subscribe((res) => {
      this.liked.set(!res.removed);
      // Refresh the post to get updated reaction count.
      this.blogApi.getById(p.id).subscribe((updated) => this.post.set(updated));
    });
  }

  deletePost() {
    const p = this.post();
    if (!p) return;
    if (!confirm('Are you sure you want to delete this post?')) return;

    this.blogApi.delete(p.id).subscribe(() => {
      window.location.href = '/blog';
    });
  }

  private generateUserId(): string {
    const id = 'user_' + Math.random().toString(36).substring(2, 10);
    localStorage.setItem('furrever_user_id', id);
    return id;
  }
}
