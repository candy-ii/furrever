import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ForumApi } from '../forum-api';
import { ForumCategory } from '../forum';

@Component({
  selector: 'app-category-manage-page',
  imports: [RouterLink, FormsModule],
  templateUrl: './category-manage-page.html',
  styleUrl: './category-manage-page.css',
})
export class CategoryManagePage implements OnInit {
  private readonly forumApi = inject(ForumApi);

  protected readonly categories = signal<ForumCategory[]>([]);
  protected name = '';
  protected description = '';
  protected readonly saving = signal(false);
  protected readonly errorMsg = signal('');

  ngOnInit() {
    this.loadCategories();
  }

  loadCategories() {
    this.forumApi.getCategories().subscribe((list) => this.categories.set(list));
  }

  createCategory() {
    if (!this.name.trim()) {
      this.errorMsg.set('Category name is required.');
      return;
    }

    this.errorMsg.set('');
    this.saving.set(true);

    this.forumApi
      .createCategory({ name: this.name, description: this.description })
      .subscribe({
        next: () => {
          this.name = '';
          this.description = '';
          this.saving.set(false);
          this.loadCategories();
        },
        error: (err) => {
          this.errorMsg.set(typeof err.error === 'string' ? err.error : 'Could not create category.');
          this.saving.set(false);
        },
      });
  }

  deleteCategory(cat: ForumCategory) {
    if (!confirm(`Delete category "${cat.name}"?`)) return;

    this.forumApi.deleteCategory(cat.id).subscribe(() => {
      this.loadCategories();
    });
  }
}
