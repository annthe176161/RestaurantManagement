import {
  Component,
  ElementRef,
  OnDestroy,
  OnInit,
  ViewChild,
  computed,
  inject,
  signal
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HubConnection, HubConnectionBuilder, HubConnectionState } from '@microsoft/signalr';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzAvatarModule } from 'ng-zorro-antd/avatar';
import { NzMessageService } from 'ng-zorro-antd/message';
import { AuthService } from '../../core/auth/auth.service';
import { BranchContextService } from '../../core/branch/branch-context.service';
import { BranchSummary, ChatMessageItem, ChatRoomOption } from '../../core/models/chat.model';
import { BranchApiService } from '../../core/services/branch-api.service';
import { ChatApiService } from '../../core/services/chat-api.service';

@Component({
  selector: 'app-chat-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzButtonModule,
    NzInputModule,
    NzTagModule,
    NzSwitchModule,
    NzAvatarModule
  ],
  templateUrl: './chat-page.component.html',
  styleUrl: './chat-page.component.scss'
})
export class ChatPageComponent implements OnInit, OnDestroy {
  @ViewChild('messagesEnd') messagesEnd?: ElementRef<HTMLElement>;

  private readonly branchApi = inject(BranchApiService);
  private readonly chatApi = inject(ChatApiService);
  private readonly message = inject(NzMessageService);
  readonly auth = inject(AuthService);
  readonly branchCtx = inject(BranchContextService);

  private hubConnection?: HubConnection;

  readonly rooms = signal<ChatRoomOption[]>([
    {
      roomKey: 'ALL_RESTAURANT',
      roomType: 'AllRestaurant',
      title: 'Chat toàn nhà hàng',
      subtitle: 'Thông báo & trao đổi chung toàn chuỗi'
    }
  ]);

  readonly activeRoom = signal<ChatRoomOption>(this.rooms()[0]);
  readonly messages = signal<ChatMessageItem[]>([]);
  readonly isConnected = signal<boolean>(false);

  draftContent = '';
  isAnnouncement = false;
  isSending = false;

  readonly canSendAnnouncement = computed(() =>
    this.auth.hasRole('SuperAdmin') || this.auth.hasRole('BranchManager')
  );

  async ngOnInit(): Promise<void> {
    this.loadBranches();
    await this.initSignalR();
    this.loadMessages(this.activeRoom().roomKey);
  }

  ngOnDestroy(): void {
    this.hubConnection?.stop();
  }

  loadBranches(): void {
    this.branchApi.getBranches(100).subscribe({
      next: (res) => {
        const allBranches: BranchSummary[] = Array.isArray(res) ? res : (res?.items ?? []);
          const myBranchId = this.branchCtx.isSuperAdmin()
            ? null
            : this.branchCtx.effectiveBranchId();

          const visibleBranches = myBranchId
            ? allBranches.filter((b) => b.id === myBranchId)
            : allBranches;

          const branchRooms: ChatRoomOption[] = visibleBranches.map((b) => ({
            roomKey: `BRANCH_${b.id}`,
            roomType: 'Branch',
            branchId: b.id,
            title: `Chat cơ sở: ${b.name}`,
            subtitle: `Nhóm nội bộ cơ sở (${b.code})`
          }));

          this.rooms.set([this.rooms()[0], ...branchRooms]);
        },
        error: () => {
          this.rooms.set([this.rooms()[0]]);
        }
      });
  }

  async selectRoom(room: ChatRoomOption): Promise<void> {
    const prevKey = this.activeRoom().roomKey;
    if (prevKey === room.roomKey) {
      return;
    }

    if (this.hubConnection?.state === HubConnectionState.Connected) {
      await this.hubConnection.invoke('LeaveRoom', prevKey).catch(() => {});
      await this.hubConnection.invoke('JoinRoom', room.roomKey).catch(() => {});
    }

    this.activeRoom.set(room);
    this.loadMessages(room.roomKey);
  }

  loadMessages(roomKey: string): void {
    this.chatApi.getMessages(roomKey).subscribe({
      next: (list) => {
        this.messages.set(list);
        this.scrollToBottom();
      },
      error: () => this.message.error('Không tải được lịch sử tin nhắn.')
    });
  }

  sendMessage(): void {
    const content = this.draftContent.trim();
    if (!content || this.isSending) {
      return;
    }

    const user = this.auth.currentUser();
    const room = this.activeRoom();
    const primaryRole = user?.roles?.[0] ?? 'Staff';

    this.isSending = true;
    this.chatApi
      .sendMessage({
        roomKey: room.roomKey,
        roomType: room.roomType,
        branchId: room.branchId ?? null,
        senderUserId: user?.userId ?? 'guest',
        senderName: user?.name || user?.userName || 'Nhân viên',
        senderRole: this.auth.getRoleLabel(primaryRole) || primaryRole,
        content,
        isAnnouncement: this.canSendAnnouncement() && this.isAnnouncement
      })
      .subscribe({
        next: (saved) => {
          this.isSending = false;
          this.draftContent = '';
          this.isAnnouncement = false;
          this.appendMessageUnique(saved);
        },
        error: (err) => {
          this.isSending = false;
          this.message.error(err?.error?.message ?? 'Không thể gửi tin nhắn.');
        }
      });
  }

  isOwnMessage(msg: ChatMessageItem): boolean {
    return msg.senderUserId === this.auth.currentUser()?.userId;
  }

  private async initSignalR(): Promise<void> {
    this.hubConnection = new HubConnectionBuilder()
      .withUrl(this.chatApi.hubUrl, { withCredentials: false })
      .withAutomaticReconnect()
      .build();

    this.hubConnection.on('ReceiveMessage', (msg: ChatMessageItem) => {
      if (msg.roomKey === this.activeRoom().roomKey) {
        this.appendMessageUnique(msg);
      }
    });

    this.hubConnection.onreconnected(async () => {
      this.isConnected.set(true);
      await this.hubConnection?.invoke('JoinRoom', this.activeRoom().roomKey).catch(() => {});
    });

    this.hubConnection.onclose(() => this.isConnected.set(false));

    try {
      await this.hubConnection.start();
      this.isConnected.set(true);
      await this.hubConnection.invoke('JoinRoom', this.activeRoom().roomKey);
    } catch {
      this.isConnected.set(false);
    }
  }

  private appendMessageUnique(msg: ChatMessageItem): void {
    this.messages.update((list) => {
      if (list.some((m) => m.id === msg.id)) {
        return list;
      }
      return [...list, msg];
    });
    this.scrollToBottom();
  }

  private scrollToBottom(): void {
    setTimeout(() => {
      this.messagesEnd?.nativeElement.scrollIntoView({ behavior: 'smooth' });
    }, 40);
  }
}
