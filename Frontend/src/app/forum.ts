// Mirrors Backend/Models/ForumThread.cs, Reply.cs, Report.cs, ForumCategory.cs, and Notification.cs.
export interface ForumThread {
  id: number;
  title: string;
  content: string;
  excerpt?: string;
  authorName: string;
  category: string;
  createdAt: string;
  updatedAt: string;
  replyCount?: number;
  replies?: ForumReply[];
}

export interface ForumReply {
  id: number;
  forumThreadId: number;
  content: string;
  authorName: string;
  createdAt: string;
  updatedAt: string;
}

export interface ForumCategory {
  id: number;
  name: string;
  description: string;
  createdAt: string;
}

export interface ForumReport {
  id: number;
  targetType: 'Thread' | 'Reply';
  targetId: number;
  reporterName: string;
  reason: string;
  status: string;
  createdAt: string;
  targetPreview?: string;
  targetAuthor?: string;
  targetLink?: string;
  contentExists?: boolean;
}

export interface AppNotification {
  id: number;
  recipientName: string;
  message: string;
  link: string;
  isRead: boolean;
  createdAt: string;
}

export interface AdminDashboardSummary {
  totalUsers: number;
  totalListings: number;
  totalBlogPosts: number;
  totalForumThreads: number;
  totalReplies: number;
  openReportsCount: number;
  totalApplications: number;
  totalDonationsAmount: number;
  pendingFundraisersCount: number;
  pendingReports: {
    id: number;
    targetType: string;
    targetId: number;
    reporterName: string;
    reason: string;
    createdAt: string;
  }[];
  pendingFundraisers: {
    id: number;
    title: string;
    creatorName: string;
    goalAmount: number;
    createdAt: string;
  }[];
}
