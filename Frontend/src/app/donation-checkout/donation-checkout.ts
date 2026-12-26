import { AfterViewInit, Component, ElementRef, inject, output, signal, viewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthApi, errorMessage } from '../auth-api';
import { DonationInput, FundraiserApi } from '../fundraiser-api';

// the popup for /fundraisers/:id/donate, which shows on top of the fundraiser's page
@Component({
  imports: [FormsModule],
  selector: 'app-donation-checkout',
  styleUrl: './donation-checkout.css',
  templateUrl: './donation-checkout.html',
})
export class DonationCheckout implements AfterViewInit {
  protected readonly authApi = inject(AuthApi);
  private readonly fundraiserApi = inject(FundraiserApi);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  private readonly popup = viewChild.required<ElementRef<HTMLDialogElement>>('popup');

  readonly donated = output<void>(); // tells the fundraiser's page to load the new total

  protected form: DonationInput = { firstName: '', lastName: '', amount: null, comment: '' };
  protected readonly triedToDonate = signal(false); // keeps the form from showing errors before donate is clicked
  protected readonly sending = signal(false); // keeps a double click from donating twice
  protected readonly error = signal('');

  // a dialog starts out closed, and showModal is what puts it on top and dims the page behind it
  ngAfterViewInit() {
    this.popup().nativeElement.showModal();
  }

  // a click counts as being on the dialog itself only when it lands outside the content, since the content fills the whole
  // popup, and this is a method because a check in the html that gives false makes angular cancel the click, which would
  // stop the donate button from sending the form
  protected closeIfOutside(event: Event) {
    const dialog = this.popup().nativeElement;
    if (event.target === dialog) dialog.close();
  }

  // whether to show "This field is required." next to a name, which only guests have to type in
  protected missing(value: string) {
    return this.triedToDonate() && !this.authApi.currentUser() && !value.trim();
  }

  protected invalidAmount() {
    return this.triedToDonate() && !(this.form.amount !== null && this.form.amount > 0);
  }

  protected donate() {
    this.triedToDonate.set(true);
    this.error.set('');
    if (this.missing(this.form.firstName) || this.missing(this.form.lastName) || this.invalidAmount()) return;

    this.sending.set(true);
    this.fundraiserApi.donate(this.fundraiserId(), this.form).subscribe({
      next: () => {
        this.donated.emit();
        this.popup().nativeElement.close();
      },
      error: (err) => {
        this.error.set(errorMessage(err));
        this.sending.set(false);
      },
    });
  }

  // runs however the popup was closed, and leaving /donate is what removes it from the page
  protected backToFundraiser() {
    this.router.navigate(['/fundraisers', this.fundraiserId()]);
  }

  // the id is in the link of the page behind the popup
  private fundraiserId() {
    return Number(this.route.parent!.snapshot.paramMap.get('id'));
  }
}
