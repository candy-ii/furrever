import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';

// mirrors what ListingController sends back for one listing, where the enums arrive as text such as "Dog"
export interface Listing {
  id: number;
  kind: 'Adoption';
  ownerId: number;
  petName: string;
  species: 'Dog' | 'Cat' | 'Bird' | 'Rabbit' | 'Other';
  otherSpecies: string | null;
  breed: string | null;
  sex: 'Male' | 'Female' | 'Unknown';
  ageGroup: 'Baby' | 'YoungAdult' | 'Adult' | 'Senior';
  age: string | null;
  description: string;
  diet: string;
  photoUrls: string[];
  extraInfo: string | null;
  status: 'Active';
  createdAt: string;
}

// every call to the backend about listings lives here
@Service()
export class ListingApi {
  private readonly http = inject(HttpClient);

  // skips the listings the page already shows and gets the next ones, with the newest first
  getListings(skip: number, take: number) {
    return this.http.get<Listing[]>('/api/listing', { params: { skip, take } });
  }
}
