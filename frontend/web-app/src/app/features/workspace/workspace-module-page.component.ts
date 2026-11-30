import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { AuthService } from '../../core/auth/auth.service';
import { environment } from '../../../environments/environment';

export interface WorkspaceRouteData {
  title: string;
  subtitle: string;
  moduleKey: string;
  highlights: string[];
  apiEndpoint?: string;
}

@Component({
  selector: 'app-workspace-module-page',
  standalone: true,
  imports: [CommonModule, NzCardModule, NzTagModule, NzButtonModule],
  templateUrl: './workspace-module-page.component.html',
  styleUrl: './workspace-module-page.component.scss'
})
export class WorkspaceModulePageComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly http = inject(HttpClient);
  readonly auth = inject(AuthService);

  data: WorkspaceRouteData = {
    title: 'Không gian làm việc',
    subtitle: '',
    moduleKey: '',
    highlights: []
  };

  liveItemCount: number | null = null;
  liveStatusText = '';

  ngOnInit(): void {
    this.route.data.subscribe((d) => {
      this.data = d as WorkspaceRouteData;
      this.liveItemCount = null;
      this.liveStatusText = '';

      if (this.data.apiEndpoint) {
        this.http
          .get<{ totalCount?: number; items?: unknown[] }>(
            `${environment.apiUrl}${this.data.apiEndpoint}`
          )
          .subscribe({
            next: (res) => {
              this.liveItemCount = res.totalCount ?? res.items?.length ?? 0;
              this.liveStatusText = 'Đã kết nối API';
            },
            error: () => {
              this.liveStatusText = 'Đang chờ dữ liệu service';
            }
          });
      }
    });
  }
}
