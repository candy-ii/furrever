import { Component, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthApi } from '../auth-api';
import { LostFoundPost } from '../lost-found-api';

// the card with all the details of one missing pet, which is its own component so that each card remembers which of its
// photos is showing
@Component({
  imports: [RouterLink],
  selector: 'app-lost-found-details',
  styleUrl: './lost-found-details.css',
  templateUrl: './lost-found-details.html',
})
export class LostFoundDetails {
  protected readonly authApi = inject(AuthApi);

  readonly post = input.required<LostFoundPost>();

  protected readonly photoIndex = signal(0); // which of the photos is showing, where 0 is the first

  // turns "2026-12-05" into "5th December", where 11, 12 and 13 are the only ones that end in 1, 2 or 3 but still get "th"
  protected formatDate(date: string) {
    const [year, month, day] = date.split('-').map(Number);
    const monthName = new Date(year, month - 1, day).toLocaleString('en-GB', { month: 'long' });
    const suffix = day >= 11 && day <= 13 ? 'th' : (['th', 'st', 'nd', 'rd'][day % 10] ?? 'th');
    return `${day}${suffix} ${monthName}`;
  }

  // step is 1 for the next photo and -1 for the previous one, and % (the remainder) wraps around at both ends
  protected movePhoto(step: number) {
    const count = this.post().photoUrls.length;
    this.photoIndex.update((i) => (i + step + count) % count);
  }
}
