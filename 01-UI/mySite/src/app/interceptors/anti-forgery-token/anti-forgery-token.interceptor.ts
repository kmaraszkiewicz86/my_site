import { Injectable } from '@angular/core';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpInterceptor,
  HttpXsrfTokenExtractor
} from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable()
export class AntiForgeryTokenInterceptor implements HttpInterceptor {

  constructor(private tokenExtractor: HttpXsrfTokenExtractor) {}

  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    let requestToken = this.tokenExtractor.getToken();

    if (requestToken) {

      let headers = req.headers.set("X-XSRF-TOKEN", requestToken);

      req.clone({
        headers: headers
      });
    }

    return next.handle(req);
  }
}
