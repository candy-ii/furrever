import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ForumApi } from '../forum-api';
import { UserSession } from '../user-session';

@Component({
  selector: 'app-thread-form',
  imports: [FormsModule, RouterLink],
  templateUrl: './thread-form.html',
  styleUrl: './thread-form.css',
})
export class ThreadForm implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly forumApi = inject(ForumApi);
  protected readonly session = inject(UserSession);

  protected title = '';
  protected category = 'General';
  protected content = '';
  protected readonly categories = signal<string[]>(['General']);

  protected editingId: number | null = null;
  protected readonly saving = signal(false);
  protected readonly errorMsg = signal('');

  ngOnInit() {
    this.forumApi.getCategories().subscribe((cats) => {
      const names = cats.map((c) => c.name);
      if (names.length > 0) {
        this.categories.set(names);
        if (!this.editingId && !names.includes(this.category)) {
          this.category = names[0];
        }
      }
    });

    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.editingId = Number(idParam);
      this.forumApi.getThread(this.editingId).subscribe((t) => {
        this.title = t.title;
        this.category = t.category;
        this.content = t.content;
      });
    }
  }

  save() {
    if (!this.title.trim() || !this.content.trim()) {
      this.errorMsg.set('Title and content are required.');
      return;
    }

    this.errorMsg.set('');
    this.saving.set(true);

    const payload = {
      title: this.title,
      content: this.content,
      category: this.category,
      authorName: this.session.currentUser(),
    };

    if (this.editingId) {
      this.forumApi.updateThread(this.editingId, payload).subscribe({
        next: () => this.router.navigate(['/forum', this.editingId]),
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
