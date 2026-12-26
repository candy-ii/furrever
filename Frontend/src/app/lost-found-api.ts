import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';

// mirrors what LostFoundController sends back for one post
export interface LostFoundPost {
  id: number;
  creatorId: number;
  petName: string;
  description: string;
  photoUrls: string[];
  city: string;
  state: string;
  country: string;
  lastSeen: string; // "YYYY-MM-DD"
  status: 'Missing' | 'Found';
  createdAt: string;
}

// what the form sends when creating a post
export type LostFoundInput = Omit<LostFoundPost, 'id' | 'creatorId' | 'status' | 'createdAt'>;

// every call to the backend about lost and found posts lives here
@Service()
export class LostFoundApi {
  private readonly http = inject(HttpClient);

  // skips the posts the page already shows and gets the next ones, where search is a city, state or country
  getPosts(search: string, skip: number, take: number) {
    return this.http.get<LostFoundPost[]>('/api/lostfound', { params: { search, skip, take } });
  }

  getMyPosts() {
    return this.http.get<LostFoundPost[]>('/api/lostfound/mine');
  }

  createPost(data: LostFoundInput) {
    return this.http.post<LostFoundPost>('/api/lostfound', data);
  }

  setStatus(id: number, status: LostFoundPost['status']) {
    return this.http.put(`/api/lostfound/${id}/status`, { status });
  }

  deletePost(id: number) {
    return this.http.delete(`/api/lostfound/${id}`);
  }
}
