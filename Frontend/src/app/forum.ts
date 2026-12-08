// Mirrors Backend/Models/ForumThread.cs, Reply.cs, Report.cs, and Notification.cs.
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

export interface ForumReport {
  id: number;
  targetType: 'Thread' | 'Reply';
  targetId: number;
  reporterName: string;
  reason: string;
  status: string;
  createdAt: string;
}

export interface AppNotification {
  id: number;
  recipientName: string;
  message: string;
  link: string;
  isRead: boolean;
  createdAt: string;
}
