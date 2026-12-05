import { Injectable, computed, inject, signal } from '@angular/core';
import { HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { NzMessageService } from 'ng-zorro-antd/message';
import { environment } from '../../../environments/environment';

export interface AppNotification {
  id: string;
  title: string;
  message: string;
  type: string;
  route?: string;
  createdAt: string;
  isRead: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class NotificationService {
  private readonly toast = inject(NzMessageService);
  private hubConnection?: HubConnection;
  private started = false;

  readonly notifications = signal<AppNotification[]>([]);
  readonly unreadCount = computed(
    () => this.notifications().filter((n) => !n.isRead).length
  );

  async start(): Promise<void> {
    if (this.started) {
      return;
    }
    this.started = true;

    this.hubConnection = new HubConnectionBuilder()
      .withUrl(`${environment.apiUrl}/hubs/chat`, { withCredentials: false })
      .withAutomaticReconnect()
      .build();

    this.hubConnection.on('ReceiveNotification', (payload: Omit<AppNotification, 'isRead'>) => {
      const item: AppNotification = {
        ...payload,
        id: String(payload.id || Date.now()),
        isRead: false
      };

      this.notifications.update((list) => [item, ...list].slice(0, 30));
      this.toast.info(`${item.title}: ${item.message}`);
    });

    try {
      await this.hubConnection.start();
    } catch {
      this.started = false;
    }
  }

  markRead(id: string): void {
    this.notifications.update((list) =>
      list.map((n) => (n.id === id ? { ...n, isRead: true } : n))
    );
  }

  markAllRead(): void {
    this.notifications.update((list) => list.map((n) => ({ ...n, isRead: true })));
  }

  clearAll(): void {
    this.notifications.set([]);
  }
}
