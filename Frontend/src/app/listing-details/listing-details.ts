import { AfterViewInit, Component, ElementRef, OnInit, inject, output, signal, viewChild } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ListingApi, Listing } from '../listing-api';
import { AuthApi, errorMessage } from '../auth-api';

// the popup for /listings/:id, which shows on top of the listings page
@Component({
  imports: [RouterLink],
  selector: 'app-listing-details',
  styleUrl: './listing-details.css',
  templateUrl: './listing-details.html',
})
export class ListingDetails implements OnInit, AfterViewInit {
  protected readonly authApi = inject(AuthApi);
  private readonly listingApi = inject(ListingApi);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  private readonly popup = viewChild.required<ElementRef<HTMLDialogElement>>('popup');

  readonly deleted = output<number>();   // tells the listings page which pet's card to remove

  protected readonly listing = signal<Listing | null>(null);
  protected readonly message = signal('');
  protected readonly photoIndex = signal(0);   // which of the pet's photos is showing, where 0 is the first

  // listens to the :id in the url, because going from one pet straight to another reuses this same popup
  ngOnInit() {
    this.route.paramMap.subscribe((params) => this.load(Number(params.get('id'))));
  }

  // a dialog starts out closed, and showModal is what puts it on top and dims the page behind it
  ngAfterViewInit() {
    this.popup().nativeElement.showModal();
  }

  private load(id: number) {
    this.listing.set(null);
    this.message.set('');
    this.photoIndex.set(0);

    this.listingApi.getListing(id).subscribe({
      next: (listing) => this.listing.set(listing),
      error: (err) => this.message.set(errorMessage(err)),
    });
  }

  // step is 1 for the next photo and -1 for the previous one, and % (the remainder) wraps around at both
  // ends, where adding count first keeps the number from going below 0
  protected movePhoto(step: number, count: number) {
    this.photoIndex.update((i) => (i + step + count) % count);
  }

  // guests are sent to log in first, with the current link passed along so that they come back to this same popup
  protected apply(id: number) {
    if (!this.authApi.currentUser()) {
      this.router.navigate(['/login'], { queryParams: { returnUrl: this.router.url } });
    } else {
      this.router.navigate(['/listings', id, 'apply'], { queryParamsHandling: 'preserve' });
    }
  }

  protected deleteListing(id: number) {
    if (!confirm('Delete this listing? This cannot be undone.')) return;
    this.listingApi.deleteListing(id).subscribe({
      next: () => {
        this.deleted.emit(id);
        this.popup().nativeElement.close();
      },
      error: (err) => this.message.set(errorMessage(err)),
    });
  }

  // runs however the popup was closed, and leaving /listings/:id is what removes it from the page, while
  // preserve keeps the search and filters in the link
  protected backToListings() {
    this.router.navigate(['/listings'], { queryParamsHandling: 'preserve' });
  }
}
