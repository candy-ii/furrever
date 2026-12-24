import { Routes } from '@angular/router';
import { Login } from './login/login';
import { Signup } from './signup/signup';
import { UserProfile } from './user-profile/user-profile';
import { EditProfileForm } from './edit-profile-form/edit-profile-form';
import { ListingsPage } from './listings-page/listings-page';
import { ListingDetails } from './listing-details/listing-details';

// each entry says which page is shown inside <router-outlet /> for which url
export const routes: Routes = [
  // the home page has nothing of its own yet, so only the header shows there
  { path: '', children: [] },
  { path: 'login', component: Login },
  { path: 'signup', component: Signup },
  // profile/edit has to come before profile/:id, because the router picks the first match
  // and would otherwise treat "edit" as an id
  { path: 'profile/edit', component: EditProfileForm },
  { path: 'profile/:id', component: UserProfile },
  // the child shows inside the listings page's own <router-outlet />, so the list stays open behind the popup
  { path: 'listings', component: ListingsPage, children: [{ path: ':id', component: ListingDetails }] },
];
