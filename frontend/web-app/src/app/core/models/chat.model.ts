// Mô hình dữ liệu Trò chuyện nội bộ và phòng chat theo chi nhánh

export interface BranchSummary {
  id: string;
  code: string;
  name: string;
}

export interface ChatRoomOption {
  roomKey: string;
  roomType: 'AllRestaurant' | 'Branch';
  branchId?: string;
  title: string;
  subtitle: string;
}

export interface ChatMessageItem {
  id: string;
  roomKey: string;
  roomType: string;
  branchId?: string;
  senderUserId: string;
  senderName: string;
  senderRole: string;
  content: string;
  isAnnouncement: boolean;
  createdAt: string;
}
