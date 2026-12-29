import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Params } from '@angular/router';
import { Listing } from './listing-api';

// mirrors what FundraiserController sends back for one fundraiser
export interface Fundraiser {
  id: number;
  creatorId: number;
  creatorName: string;
  petName: string;
  species: Listing['species'];
  otherSpecies: string | null;
  goalAmount: number;
  amountRaised: number;
  description: string;
  photoUrls: string[];
  status: 'Pending' | 'Approved';
  isOpen: boolean;
  createdAt: string;
}

// one fundraiser's own page, which also shows its latest donations
export interface FundraiserPage {
  fundraiser: Fundraiser;
  recentDonations: { id: number; donorFirstName: string; amount: number; comment: string | null }[];
}

// what the form sends when creating a fundraiser, where species and goalAmount are null until something is entered
export interface FundraiserInput {
  petName: string;
  species: Listing['species'] | null;
  otherSpecies: string;
  goalAmount: number | null;
  description: string;
  photoUrls: string[];
}

// one donation that the logged-in user has made
export interface MyDonation {
  id: number;
  fundraiserId: number;
  petName: string;
  photoUrl: string;
  amount: number;
  comment: string | null;
  createdAt: string;
}

// what the donation popup sends, where the names are only used for guests
export interface DonationInput {
  firstName: string;
  lastName: string;
  amount: number | null;
  comment: string;
}

// every call to the backend about fundraisers and donations lives here
@Service()
export class FundraiserApi {
  private readonly http = inject(HttpClient);

  // skips the fundraisers the page already shows and gets the next ones, where filters are the ones from the link,
  // such as { species: 'Dog', sort: 'AmountLeft' }
  getFundraisers(skip: number, take: number, filters: Params) {
    return this.http.get<Fundraiser[]>('/api/fundraiser', { params: { ...filters, skip, take } });
  }

  getFundraiser(id: number) {
    return this.http.get<FundraiserPage>(`/api/fundraiser/${id}`);
  }

  getMyFundraisers() {
    return this.http.get<Fundraiser[]>('/api/fundraiser/mine');
  }

  getMyDonations() {
    return this.http.get<MyDonation[]>('/api/fundraiser/donations');
  }

  createFundraiser(data: FundraiserInput) {
    return this.http.post<Fundraiser>('/api/fundraiser', data);
  }

  approveFundraiser(id: number) {
    return this.http.put(`/api/fundraiser/${id}/approve`, {});
  }

  rejectFundraiser(id: number) {
    return this.http.put(`/api/fundraiser/${id}/reject`, {});
  }

  closeFundraiser(id: number) {
    return this.http.put(`/api/fundraiser/${id}/close`, {});
  }

  deleteFundraiser(id: number) {
    return this.http.delete(`/api/fundraiser/${id}`);
  }

  donate(id: number, data: DonationInput) {
    return this.http.post(`/api/fundraiser/${id}/donate`, data);
  }
}
