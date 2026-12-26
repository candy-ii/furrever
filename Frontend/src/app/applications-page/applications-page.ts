import { Component, OnInit, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthApi, errorMessage } from '../auth-api';
import { ApplicationApi } from '../application-api';

// the page for /profile/:id/applications, which lists the pets that the user has applied for
@Component({
  imports: [DatePipe, RouterLink],
  selector: 'app-applications-page',
  styleUrl: './applications-page.css',
  templateUrl: './applications-page.html',
})
export class ApplicationsPage implements OnInit {
  protected readonly authApi = inject(AuthApi);
  protected readonly applicationApi = inject(ApplicationApi);
  protected readonly router = inject(Router);

  protected readonly id = Number(inject(ActivatedRoute).snapshot.paramMap.get('id'));

  ngOnInit() {
    this.applicationApi.loadMine();
  }

  protected revoke(id: number, petName: string) {
    if (!confirm(`Revoke your application for ${petName}? This cannot be undone.`)) return;
    this.applicationApi.revoke(id).subscribe({
      error: (err) => this.applicationApi.error.set(errorMessage(err)),
    });
  }
}
