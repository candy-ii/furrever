import { Routes } from '@angular/router';
import { BlogList } from './blog-list/blog-list';
import { BlogDetail } from './blog-detail/blog-detail';
import { BlogEditor } from './blog-editor/blog-editor';
import { ForumPage } from './forum-page/forum-page';
import { ThreadForm } from './thread-form/thread-form';
import { ThreadPage } from './thread-page/thread-page';
import { NotificationsPage } from './notifications-page/notifications-page';

export const routes: Routes = [
  // Public blog pages (F18)
  { path: 'blog', component: BlogList },
  { path: 'blog/:id', component: BlogDetail },

  // Admin blog management (F18)
  { path: 'admin/blog/new', component: BlogEditor },
  { path: 'admin/blog/edit/:id', component: BlogEditor },

  // Forum threads & replies (FR10 & FR11)
  { path: 'forum', component: ForumPage },
  { path: 'forum/new', component: ThreadForm },
  { path: 'forum/edit/:id', component: ThreadForm },
  { path: 'forum/:id', component: ThreadPage },

  // Notifications for thread authors & admins
  { path: 'notifications', component: NotificationsPage },
];
