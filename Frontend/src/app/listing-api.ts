import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Params } from '@angular/router';

// mirrors what ListingController sends back for one listing, where the enums arrive as text such as "Dog"
export interface Listing {
  id: number;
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
  status: 'Available' | 'Adopted';
  createdAt: string;
}

// what the form sends when creating or editing a listing, where the three choices are null until something is picked
export type ListingInput = Omit<Listing, 'id' | 'ownerId' | 'status' | 'createdAt' | 'species' | 'sex' | 'ageGroup'> & {
  species: Listing['species'] | null;
  sex: Listing['sex'] | null;
  ageGroup: Listing['ageGroup'] | null;
};

// every call to the backend about listings lives here
@Service()
export class ListingApi {
  private readonly http = inject(HttpClient);

  // skips the listings the page already shows and gets the next ones, with the newest first, where
  // filters are the ones from the link, such as { species: 'Dog' }
  getListings(skip: number, take: number, filters: Params) {
    return this.http.get<Listing[]>('/api/listing', { params: { ...filters, skip, take } });
  }

  // every listing that the logged-in user has created
  getMyListings() {
    return this.http.get<Listing[]>('/api/listing/mine');
  }

  getListing(id: number) {
    return this.http.get<Listing>(`/api/listing/${id}`);
  }

  createListing(data: ListingInput) {
    return this.http.post<Listing>('/api/listing', data);
  }

  updateListing(id: number, data: ListingInput) {
    return this.http.put<Listing>(`/api/listing/${id}`, data);
  }

  setStatus(id: number, status: Listing['status']) {
    return this.http.put(`/api/listing/${id}/status`, { status });
  }

  deleteListing(id: number) {
    return this.http.delete(`/api/listing/${id}`);
  }
}
