import { AfterViewInit, Component, ElementRef, OnInit, inject, output, signal, viewChild } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import { errorMessage } from '../auth-api';
import { ApplicationApi, ApplicationReview, ApplicationStatus } from '../application-api';

// the popup where the pet's owner sees one applicant's details and approves or rejects them, which works like the
// pet's popup in listing-details
@Component({
  imports: [RouterLink],
  selector: 'app-application-details',
  styleUrl: './application-details.css',
  templateUrl: './application-details.html',
})
export class ApplicationDetails implements OnInit, AfterViewInit {
  private readonly applicationApi = inject(ApplicationApi);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  private readonly popup = viewChild.required<ElementRef<HTMLDialogElement>>('popup');

  // tells the page which row to update, where a null status means that the application was rejected and is gone
  readonly decided = output<{ id: number; status: ApplicationStatus | null }>();

  protected readonly application = signal<ApplicationReview | null>(null);
  protected readonly message = signal('');

  ngOnInit() {
    this.applicationApi.getApplication(Number(this.route.snapshot.paramMap.get('applicationId'))).subscribe({
      next: (application) => this.application.set(application),
      error: (err) => this.message.set(errorMessage(err)),
    });
  }

  // a dialog starts out closed, and showModal is what puts it on top and dims the page behind it
  ngAfterViewInit() {
    this.popup().nativeElement.showModal();
  }

  protected approve(id: number) {
    if (!confirm("Are you sure? If you approve, this user can see your profile even if it's private and contact you.")) return;
    this.finish(this.applicationApi.approve(id), id, 'Approved');
  }

  protected reject(id: number) {
    if (!confirm('Are you sure? This action cannot be undone.')) return;
    this.finish(this.applicationApi.reject(id), id, null);
  }

  protected removeApproval(id: number) {
    if (!confirm('Are you sure? The application will go back to pending.')) return;
    this.finish(this.applicationApi.removeApproval(id), id, 'Pending');
  }

  // sends the decision, then updates the row behind the popup and closes the popup
  private finish(request: Observable<unknown>, id: number, status: ApplicationStatus | null) {
    request.subscribe({
      next: () => {
        this.decided.emit({ id, status });
        this.popup().nativeElement.close();
      },
      error: (err) => this.message.set(errorMessage(err)),
    });
  }

  // runs however the popup was closed, and leaving its link is what removes it from the page, where the user's id
  // comes from the link of the page behind it
  protected backToListings() {
    this.router.navigate(['/profile', this.route.parent!.snapshot.paramMap.get('id'), 'listings']);
  }
}
