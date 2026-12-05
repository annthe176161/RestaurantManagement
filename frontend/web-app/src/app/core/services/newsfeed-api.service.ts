import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { NewsfeedPostDto } from '../models/newsfeed.model';

/**
 * Service giao tiếp API Bảng tin Newsfeed và tải ảnh bài viết.
 */
@Injectable({ providedIn: 'root' })
export class NewsfeedApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/newsfeed`;

  getPosts(branchId?: string | null): Observable<NewsfeedPostDto[]> {
    let params = new HttpParams();
    if (branchId) {
      params = params.set('branchId', branchId);
    }
    return this.http.get<NewsfeedPostDto[]>(this.baseUrl, { params });
  }

  uploadImage(file: File): Observable<string> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<string>(`${this.baseUrl}/upload`, formData);
  }

  createPost(payload: Record<string, unknown>): Observable<NewsfeedPostDto> {
    return this.http.post<NewsfeedPostDto>(this.baseUrl, payload);
  }

  updatePost(id: string, payload: Record<string, unknown>): Observable<NewsfeedPostDto> {
    return this.http.put<NewsfeedPostDto>(`${this.baseUrl}/${id}`, payload);
  }

  deletePost(id: string): Observable<boolean> {
    return this.http.delete<boolean>(`${this.baseUrl}/${id}`);
  }

  toggleLike(id: string, liked: boolean): Observable<NewsfeedPostDto> {
    return this.http.post<NewsfeedPostDto>(`${this.baseUrl}/${id}/like?liked=${liked}`, {});
  }

  resolveMediaUrl(url?: string | null): string {
    if (!url) {
      return '';
    }
    return url.startsWith('/uploads/') ? `${environment.apiUrl}${url}` : url;
  }
}
