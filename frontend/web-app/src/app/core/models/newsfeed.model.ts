// Mô hình dữ liệu Bảng tin Newsfeed

export interface NewsfeedPostDto {
  id: string;
  branchId?: string | null;
  branchName: string;
  authorUserId: string;
  authorName: string;
  publishedAt: string;
  category: string;
  title: string;
  content: string;
  mediaType?: string | null;
  mediaUrl?: string | null;
  likes: number;
  comments: number;
}

export interface NewsfeedPostItem {
  id: string;
  branchName: string;
  authorName: string;
  publishedAt: string;
  category: 'Khuyến mãi' | 'Món mới' | 'Sự kiện';
  title: string;
  content: string;
  mediaType?: 'image' | 'video';
  mediaUrl?: string;
  posterUrl?: string;
  likes: number;
  comments: number;
  likedByMe?: boolean;
}
