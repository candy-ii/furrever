import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';

// the search bar and filter box above the listings, which only change the link, while the listings page
// watches the link and does the actual fetching
@Component({
  imports: [FormsModule],
  selector: 'app-search-filters',
  styleUrl: './search-filters.css',
  templateUrl: './search-filters.html',
})
export class SearchFilters implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  protected readonly open = signal(false);   // whether the filter box is showing

  // one row of radio buttons each, where the values match the enums in the backend's Listing.cs
  protected readonly groups = [
    { name: 'species', label: 'Type', options: ['Dog', 'Cat', 'Bird', 'Rabbit', 'Other'] },
    { name: 'ageGroup', label: 'Age', options: ['Baby', 'YoungAdult', 'Adult', 'Senior'] },
    { name: 'sex', label: 'Sex', options: ['Male', 'Female', 'Unknown'] },
  ];

  // what is typed and picked right now, where an empty filter means Any
  protected values: Record<string, string> = { search: '', species: '', ageGroup: '', sex: '' };

  // copies the link into the form, so that it still shows the right choices after a refresh or going back
  ngOnInit() {
    this.route.queryParams.subscribe((params) => {
      for (const name of Object.keys(this.values)) this.values[name] = params[name] ?? '';
    });
  }

  // clears the form and applies it, which takes the link back to plain /listings with every pet showing
  protected reset() {
    this.values = { search: '', species: '', ageGroup: '', sex: '' };
    this.apply();
  }

  // puts the choices in the link, such as /listings?species=Dog&sex=Male, where null leaves one out
  protected apply() {
    this.open.set(false);
    this.router.navigate(['/listings'], {
      queryParams: {
        search: this.values['search'].trim() || null,
        species: this.values['species'] || null,
        ageGroup: this.values['ageGroup'] || null,
        sex: this.values['sex'] || null,
      },
    });
  }
}
