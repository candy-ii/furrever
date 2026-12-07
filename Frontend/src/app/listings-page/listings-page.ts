import {
  AfterViewInit,
  Component,
  ElementRef,
  Injector,
  OnDestroy,
  afterNextRender,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { ListingApi, Listing } from '../listing-api';
import { errorMessage } from '../auth-api';

@Component({
  imports: [],
  selector: 'app-listings-page',
  styleUrl: './listings-page.css',
  templateUrl: './listings-page.html',
})
export class ListingsPage implements AfterViewInit, OnDestroy {
  private readonly listingApi = inject(ListingApi);
  private readonly injector = inject(Injector);

  // the invisible div below the grid, which loads the next batch when it comes into view
  private readonly marker = viewChild.required<ElementRef<HTMLElement>>('marker');
  private observer?: IntersectionObserver;
  private loading = false;

  protected readonly listings = signal<Listing[]>([]);
  protected readonly done = signal(false);   // true once the backend has no more listings to give
  protected readonly message = signal('');

  // the grid starts empty, so the marker is already in view and loads the first batch
  ngAfterViewInit() {
    this.observer = new IntersectionObserver((entries) => {
      if (entries[0].isIntersecting) this.loadMore();
    });
    this.observer.observe(this.marker().nativeElement);
  }

  ngOnDestroy() {
    this.observer?.disconnect();
  }

  private loadMore() {
    if (this.loading || this.done()) return;
    this.loading = true;

    // 6 on the 3-column layout and 2 on phones, matching the max-width in listings-page.css
    const take = matchMedia('(max-width: 600px)').matches ? 2 : 6;

    this.listingApi.getListings(this.listings().length, take).subscribe({
      next: (batch) => {
        this.listings.update((shown) => [...shown, ...batch]);
        this.loading = false;

        // getting fewer than asked for means the backend ran out, so there is nothing left to watch for
        if (batch.length < take) {
          this.done.set(true);
          this.observer?.disconnect();
          return;
        }

        // re-watches the marker once the new cards are drawn, since the observer only reports changes and a tall screen may still show it
        afterNextRender(
          () => {
            const el = this.marker().nativeElement;
            this.observer?.unobserve(el);
            this.observer?.observe(el);
          },
          { injector: this.injector },
        );
      },
      error: (err) => {
        this.message.set(errorMessage(err));
        this.loading = false;
      },
    });
  }
}
