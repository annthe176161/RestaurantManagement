import { HttpErrorResponse, HttpInterceptorFn, HttpResponse } from '@angular/common/http';
import { map } from 'rxjs';

interface ApiResponseEnvelope<T = unknown> {
  success: boolean;
  code?: string | null;
  message?: string | null;
  data?: T;
}

function isApiResponseEnvelope(body: unknown): body is ApiResponseEnvelope {
  return (
    typeof body === 'object' &&
    body !== null &&
    'success' in body &&
    typeof (body as ApiResponseEnvelope).success === 'boolean' &&
    'data' in body
  );
}

export const apiResponseInterceptor: HttpInterceptorFn = (req, next) =>
  next(req).pipe(
    map((event) => {
      if (event instanceof HttpResponse && isApiResponseEnvelope(event.body)) {
        if (!event.body.success) {
          throw new HttpErrorResponse({
            status: 200,
            statusText: 'BusinessError',
            url: event.url ?? undefined,
            error: {
              code: event.body.code,
              message: event.body.message ?? 'Yêu cầu không thành công.'
            }
          });
        }

        return event.clone({ body: event.body.data });
      }
      return event;
    })
  );
