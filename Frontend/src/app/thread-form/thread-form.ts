import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ForumApi } from '../forum-api';
import { AuthApi } from '../auth-api';

@Component({
  selector: 'app-thread-form',
  imports: [FormsModule, RouterLink],
  templateUrl: './thread-form.html',
  styleUrl: './thread-form.css',
})
export class ThreadForm implements OnInit {
  private readonly route = inject(ActivatedRoute);
  protected readonly router = inject(Router);
  private readonly forumApi = inject(ForumApi);
  protected readonly authApi = inject(AuthApi);

  // Signals ensure Angular (zoneless) always re-renders as soon as the thread loads.
  protected readonly title = signal('');
  protected readonly category = signal('General');
  protected readonly content = signal('');
  protected readonly categories = signal<string[]>(['General']);

  protected readonly editingId = signal<number | null>(null);
  protected readonly authorId = signal<number | null>(null); // stays null when creating
  protected readonly loading = signal(false);
  protected readonly saving = signal(false);
  protected readonly errorMsg = signal('');

  ngOnInit() {
    this.forumApi.getCategories().subscribe((cats) => {
      const names = cats.map((c) => c.name);
      if (names.length > 0) {
        this.categories.set(names);
        if (!this.editingId() && !names.includes(this.category())) {
          this.category.set(names[0]);
        }
      }
    });

    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      const id = Number(idParam);
      this.editingId.set(id);
      this.loading.set(true);

      this.forumApi.getThread(id).subscribe({
        next: (t) => {
          this.authorId.set(t.authorId);
          this.title.set(t.title);
          this.category.set(t.category);
          this.content.set(t.content);
          this.loading.set(false);
        },
        error: () => {
          this.errorMsg.set('Could not load thread.');
          this.loading.set(false);
        },
      });
    }
  }

  save() {
    if (this.loading()) return;

    const title = this.title().trim();
    const content = this.content().trim();
    const category = this.category();

    if (!title || !content) {
      this.errorMsg.set('Title and content are required.');
      return;
    }

    this.errorMsg.set('');
    this.saving.set(true);

    const payload = { title, content, category };
    const id = this.editingId();

    if (id) {
      this.forumApi.updateThread(id, payload).subscribe({
        next: () => this.router.navigate(['/forum', id]),
        error: () => {
          this.errorMsg.set('Could not update thread.');
          this.saving.set(false);
        },
      });
    } else {
      this.forumApi.createThread(payload).subscribe({
        next: (created) => this.router.navigate(['/forum', created.id]),
        error: () => {
          this.errorMsg.set('Could not create thread.');
          this.saving.set(false);
        },
      });
    }
  }
}
