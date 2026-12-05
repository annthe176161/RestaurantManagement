import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ChatMessageItem } from '../models/chat.model';

/**
 * Service giao tiếp API Trò chuyện nội bộ và cung cấp địa chỉ SignalR Hub.
 */
@Injectable({ providedIn: 'root' })
export class ChatApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/chat`;

  readonly hubUrl = `${environment.apiUrl}/hubs/chat`;

  getMessages(roomKey: string): Observable<ChatMessageItem[]> {
    const params = new HttpParams().set('roomKey', roomKey);
    return this.http.get<ChatMessageItem[]>(`${this.baseUrl}/messages`, { params });
  }

  sendMessage(payload: Record<string, unknown>): Observable<ChatMessageItem> {
    return this.http.post<ChatMessageItem>(`${this.baseUrl}/messages`, payload);
  }
}
