import { Routes } from '@angular/router';
import { Login } from './login/login';
import { Signup } from './signup/signup';
import { UserProfile } from './user-profile/user-profile';
import { EditProfileForm } from './edit-profile-form/edit-profile-form';
import { ListingsPage } from './listings-page/listings-page';
import { ListingDetails } from './listing-details/listing-details';
import { AdoptionListingForm } from './adoption-listing-form/adoption-listing-form';
import { AdoptionApplicationForm } from './adoption-application-form/adoption-application-form';
import { ApplicationsPage } from './applications-page/applications-page';
import { MyListingsPage } from './my-listings-page/my-listings-page';
import { ApplicationDetails } from './application-details/application-details';
import { FavouritesPage } from './favourites-page/favourites-page';
import { DonationPage } from './donation-page/donation-page';
import { FundraiserForm } from './fundraiser-form/fundraiser-form';
import { FundraiserDetails } from './fundraiser-details/fundraiser-details';
import { DonationCheckout } from './donation-checkout/donation-checkout';
import { MyFundraisersPage } from './my-fundraisers-page/my-fundraisers-page';
import { MyDonationsPage } from './my-donations-page/my-donations-page';
import { LostFoundPage } from './lost-found-page/lost-found-page';
import { LostFoundForm } from './lost-found-form/lost-found-form';
import { MyLostFoundPage } from './my-lost-found-page/my-lost-found-page';
import { InboxPage } from './inbox-page/inbox-page';
import { ConversationPage } from './conversation-page/conversation-page';
import { NotificationPage } from './notification-page/notification-page';
import { BlogList } from './blog-list/blog-list';
import { BlogDetail } from './blog-detail/blog-detail';
import { BlogEditor } from './blog-editor/blog-editor';
import { ForumPage } from './forum-page/forum-page';
import { ThreadForm } from './thread-form/thread-form';
import { ThreadPage } from './thread-page/thread-page';
import { AdminDashboard } from './admin-dashboard/admin-dashboard';
import { CategoryManagePage } from './category-manage-page/category-manage-page';
import { ModerationQueue } from './moderation-queue/moderation-queue';
import { FundraiserApproval } from './fundraiser-approval/fundraiser-approval';
import { adminGuard } from './admin-guard';

// each entry says which page is shown inside <router-outlet /> for which url
export const routes: Routes = [
  // the home page is only the header, which fills the whole screen there
  { path: '', children: [] },
  { path: 'login', component: Login },
  { path: 'signup', component: Signup },
  // profile/edit has to come before profile/:id, because the router picks the first match
  // and would otherwise treat "edit" as an id
  { path: 'profile/edit', component: EditProfileForm },
  { path: 'profile/:id', component: UserProfile },
  { path: 'profile/:id/applications', component: ApplicationsPage },
  // the child is the popup with one applicant's details, which shows on top of the page like the pet's popup does
  {
    path: 'profile/:id/listings',
    component: MyListingsPage,
    children: [{ path: 'applications/:applicationId', component: ApplicationDetails }],
  },
  { path: 'profile/:id/favourites', component: FavouritesPage },
  { path: 'profile/:id/fundraisers', component: MyFundraisersPage },
  { path: 'profile/:id/donations', component: MyDonationsPage },
  { path: 'profile/:id/lost-found', component: MyLostFoundPage },
  { path: 'user/notifications', component: NotificationPage },
  // these two come before listings/:id for the same reason, so that "new" isn't treated as an id
  { path: 'listings/new', component: AdoptionListingForm },
  { path: 'listings/:id/edit', component: AdoptionListingForm },
  { path: 'listings/:id/apply', component: AdoptionApplicationForm },
  // the child shows inside the listings page's own <router-outlet />, so the list stays open behind the popup
  { path: 'listings', component: ListingsPage, children: [{ path: ':id', component: ListingDetails }] },

  // fundraisers/new comes before fundraisers/:id, so that "new" isn't treated as an id, and the child is the donation
  // popup, which shows on top of the fundraiser's page
  { path: 'fundraisers', component: DonationPage },
  { path: 'fundraisers/new', component: FundraiserForm },
  { path: 'fundraisers/:id', component: FundraiserDetails, children: [{ path: 'donate', component: DonationCheckout }] },

  { path: 'messages', component: InboxPage },
  { path: 'messages/:userId', component: ConversationPage },

  { path: 'lost-found', component: LostFoundPage },
  { path: 'lost-found/new', component: LostFoundForm },

  // Public blog pages (F18)
  { path: 'blog', component: BlogList },
  { path: 'blog/:id', component: BlogDetail },

  // Admin blog management (F18)
  { path: 'admin/blog/new', component: BlogEditor, canActivate: [adminGuard] },
  { path: 'admin/blog/edit/:id', component: BlogEditor, canActivate: [adminGuard] },

  // Forum threads & replies (FR10 & FR11)
  { path: 'forum', component: ForumPage },
  { path: 'forum/new', component: ThreadForm },
  { path: 'forum/edit/:id', component: ThreadForm },
  { path: 'forum/:id', component: ThreadPage },

  // Admin dashboard, categories, & moderation (FR19 & FR20)
  // the child is the popup where the admin approves or rejects a fundraiser, which shows on top of the dashboard
  {
    path: 'admin',
    component: AdminDashboard,
    canActivate: [adminGuard],
    children: [{ path: 'fundraisers/:fundraiserId', component: FundraiserApproval }],
  },
  { path: 'admin/categories', component: CategoryManagePage, canActivate: [adminGuard] },
  { path: 'admin/moderation', component: ModerationQueue, canActivate: [adminGuard] },

  // any other address goes to the home page, and has to stay last, since the router picks the first match
  { path: '**', redirectTo: '' },
];
