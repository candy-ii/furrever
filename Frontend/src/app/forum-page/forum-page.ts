import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { ForumApi } from '../forum-api';
import { ForumThread } from '../forum';

@Component({
  selector: 'app-forum-page',
  imports: [RouterLink, DatePipe],
  templateUrl: './forum-page.html',
  styleUrl: './forum-page.css',
})
export class ForumPage implements OnInit {
  private readonly forumApi = inject(ForumApi);

  protected readonly threads = signal<ForumThread[]>([]);
  protected readonly selectedCategory = signal<string>('All');
  protected readonly categories = ['All', 'General', 'Pet Care', 'Health & Vets', 'Adoption Advice'];

  protected readonly filteredThreads = computed(() => {
    const cat = this.selectedCategory();
    const list = this.threads();
    return cat === 'All' ? list : list.filter((t) => t.category === cat);
  });

  ngOnInit() {
    this.forumApi.getThreads().subscribe((threads) => this.threads.set(threads));
  }

  selectCategory(cat: string) {
    this.selectedCategory.set(cat);
  }
}
