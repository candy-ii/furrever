import { AfterViewInit, Component, ElementRef, OnInit, inject, output, signal, viewChild } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { Observable } from 'rxjs';
import { errorMessage } from '../auth-api';
import { Fundraiser, FundraiserApi } from '../fundraiser-api';

// the popup where the admin sees one pending fundraiser and approves or rejects it, which works like the one for
// applicants in application-details
@Component({
  imports: [CurrencyPipe],
  selector: 'app-fundraiser-approval',
  styleUrl: './fundraiser-approval.css',
  templateUrl: './fundraiser-approval.html',
})
export class FundraiserApproval implements OnInit, AfterViewInit {
  private readonly fundraiserApi = inject(FundraiserApi);
  private readonly route = inject(ActivatedRoute);
  protected readonly router = inject(Router);

  private readonly popup = viewChild.required<ElementRef<HTMLDialogElement>>('popup');

  readonly decided = output<void>(); // tells the dashboard to load its numbers and list again

  protected readonly fundraiser = signal<Fundraiser | null>(null);
  protected readonly message = signal('');
  protected readonly photoIndex = signal(0); // which of the photos is showing, where 0 is the first

  ngOnInit() {
    this.fundraiserApi.getFundraiser(Number(this.route.snapshot.paramMap.get('fundraiserId'))).subscribe({
      next: (page) => this.fundraiser.set(page.fundraiser),
      error: (err) => this.message.set(errorMessage(err)),
    });
  }

  // a dialog starts out closed, and showModal is what puts it on top and dims the page behind it
  ngAfterViewInit() {
    this.popup().nativeElement.showModal();
  }

  // step is 1 for the next photo and -1 for the previous one, and % (the remainder) wraps around at both ends
  protected movePhoto(step: number, count: number) {
    this.photoIndex.update((i) => (i + step + count) % count);
  }

  protected approve(id: number) {
    this.finish(this.fundraiserApi.approveFundraiser(id));
  }

  protected reject(id: number) {
    if (!confirm('Are you sure? The fundraiser will be deleted, and this action cannot be undone.')) return;
    this.finish(this.fundraiserApi.rejectFundraiser(id));
  }

  // sends the decision, then updates the dashboard behind the popup and closes the popup
  private finish(request: Observable<unknown>) {
    request.subscribe({
      next: () => {
        this.decided.emit();
        this.popup().nativeElement.close();
      },
      error: (err) => this.message.set(errorMessage(err)),
    });
  }
}
