import {
  AfterViewInit,
  Component,
  ElementRef,
  Injector,
  OnDestroy,
  OnInit,
  afterNextRender,
  computed,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { ActivatedRoute, Params, RouterLink, RouterOutlet } from '@angular/router';
import { Subscription } from 'rxjs';
import { ListingApi, Listing } from '../listing-api';
import { AuthApi, errorMessage } from '../auth-api';
import { ListingDetails } from '../listing-details/listing-details';
import { SearchFilters } from '../search-filters/search-filters';
import { FavouriteButton } from '../favourite-button/favourite-button';

@Component({
  imports: [RouterLink, RouterOutlet, SearchFilters, FavouriteButton],
  selector: 'app-listings-page',
  styleUrl: './listings-page.css',
  templateUrl: './listings-page.html',
})
export class ListingsPage implements OnInit, AfterViewInit, OnDestroy {
  protected readonly authApi = inject(AuthApi);
  private readonly listingApi = inject(ListingApi);
  private readonly route = inject(ActivatedRoute);
  private readonly injector = inject(Injector);

  // the invisible div below the grid, which loads the next batch when it comes into view
  private readonly marker = viewChild.required<ElementRef<HTMLElement>>('marker');
  private observer?: IntersectionObserver;
  private loading = false;
  private request?: Subscription;   // the batch being fetched, kept so that it can be cancelled

  protected readonly listings = signal<Listing[]>([]);
  protected readonly done = signal(false);   // true once the backend has no more listings to give
  protected readonly message = signal('');

  // the search and filters from the link, such as { species: 'Dog', sex: 'Male' }
  private readonly filters = signal<Params>({});
  protected readonly filtered = computed(() => Object.keys(this.filters()).length > 0);

  // runs once at the start and again whenever the search or filters in the link change, emptying the grid so
  // that it loads from the beginning, and cancelling any batch still on its way since it has the old filters
  ngOnInit() {
    this.route.queryParams.subscribe((params) => {
      this.request?.unsubscribe();
      this.loading = false;
      this.filters.set(params);
      this.listings.set([]);
      this.done.set(false);
      this.message.set('');
      this.watchMarker();
    });
  }

  ngAfterViewInit() {
    this.observer = new IntersectionObserver((entries) => {
      if (entries[0].isIntersecting) this.loadMore();
    });
  }

  ngOnDestroy() {
    this.observer?.disconnect();
  }

  // runs when a popup opens, so that deleting its pet also removes the card from the grid behind it
  protected watchPopup(popup: ListingDetails) {
    popup.deleted.subscribe((id) => this.listings.update((shown) => shown.filter((l) => l.id !== id)));
  }

  // re-watches the marker once the page is drawn, since the observer only reports changes and the marker may already
  // be in view, either because the grid is empty or because the screen is tall
  private watchMarker() {
    afterNextRender(
      () => {
        const el = this.marker().nativeElement;
        this.observer?.unobserve(el);
        this.observer?.observe(el);
      },
      { injector: this.injector },
    );
  }

  private loadMore() {
    if (this.loading || this.done()) return;
    this.loading = true;

    // 6 on the 3-column layout and 2 on phones, matching the max-width in listings-page.css
    const take = matchMedia('(max-width: 600px)').matches ? 2 : 6;

    this.request = this.listingApi.getListings(this.listings().length, take, this.filters()).subscribe({
      next: (batch) => {
        this.listings.update((shown) => [...shown, ...batch]);
        this.loading = false;

        // getting fewer than asked for means the backend ran out, so there is nothing left to watch for
        if (batch.length < take) {
          this.done.set(true);
          this.observer?.disconnect();
          return;
        }

        this.watchMarker();
      },
      error: (err) => {
        this.message.set(errorMessage(err));
        this.loading = false;
      },
    });
  }
}
