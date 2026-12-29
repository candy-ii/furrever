import { AfterViewInit, Component, ElementRef, OnInit, inject, signal, viewChild } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { BlogApi } from '../blog-api';

@Component({
  selector: 'app-blog-editor',
  imports: [FormsModule, RouterLink],
  templateUrl: './blog-editor.html',
  styleUrl: './blog-editor.css',
})
export class BlogEditor implements OnInit, AfterViewInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly blogApi = inject(BlogApi);

  private readonly editorDiv = viewChild<ElementRef<HTMLDivElement>>('editorDiv');

  // Signals ensure Angular (zoneless) immediately re-renders when async data arrives.
  protected readonly title = signal('');
  protected readonly authorName = signal('');
  protected readonly content = signal('');

  /** null = creating a new post; number = editing existing post id. */
  protected readonly editingId = signal<number | null>(null);
  protected readonly loading = signal(false);
  protected readonly saving = signal(false);

  private pendingHtml: string | null = null;

  ngOnInit() {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      const id = Number(idParam);
      this.editingId.set(id);
      this.loading.set(true);

      this.blogApi.getById(id).subscribe({
        next: (post) => {
          this.title.set(post.title);
          this.authorName.set(post.authorName);
          this.content.set(post.content);
          this.setEditorHtml(post.content);
          this.loading.set(false);
        },
        error: () => {
          this.loading.set(false);
          alert('Could not load blog post.');
        },
      });
    }
  }

  ngAfterViewInit() {
    if (this.pendingHtml !== null) {
      this.setEditorHtml(this.pendingHtml);
    }
  }

  private setEditorHtml(html: string) {
    const el = this.editorDiv()?.nativeElement;
    if (el) {
      el.innerHTML = html;
      this.pendingHtml = null;
    } else {
      // If the view isn't initialized yet, apply once ngAfterViewInit runs.
      this.pendingHtml = html;
    }
  }

  private syncContentFromEditor() {
    const el = this.editorDiv()?.nativeElement;
    if (el) {
      this.content.set(el.innerHTML);
    }
  }

  save() {
    if (this.loading()) return;

    this.syncContentFromEditor();

    const title = this.title().trim();
    const content = this.content().trim();
    const authorName = this.authorName().trim() || 'Admin';

    if (!title || !content) {
      alert('Title and content are required.');
      return;
    }

    this.saving.set(true);
    const payload = { title, content, authorName };
    const id = this.editingId();

    if (id) {
      this.blogApi.update(id, payload).subscribe({
        next: () => this.router.navigate(['/blog', id]),
        error: () => this.saving.set(false),
      });
    } else {
      this.blogApi.create(payload).subscribe({
        next: (created) => this.router.navigate(['/blog', created.id]),
        error: () => this.saving.set(false),
      });
    }
  }

  // ─── Simple rich-text toolbar helpers ─────────────────────────────────
  execCmd(command: string, value: string = '') {
    this.editorDiv()?.nativeElement.focus();
    document.execCommand(command, false, value);
    this.syncContentFromEditor();
  }

  insertHeading() {
    this.editorDiv()?.nativeElement.focus();
    document.execCommand('formatBlock', false, 'h2');
    this.syncContentFromEditor();
  }

  insertParagraph() {
    this.editorDiv()?.nativeElement.focus();
    document.execCommand('formatBlock', false, 'p');
    this.syncContentFromEditor();
  }

  onContentChange(event: Event) {
    // Only read from DOM — never write back via [innerHTML] while typing,
    // otherwise the caret resets to position 0 and text comes out backwards.
    this.content.set((event.target as HTMLElement).innerHTML);
  }
}
