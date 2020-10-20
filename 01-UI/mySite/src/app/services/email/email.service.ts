import { Injectable } from '@angular/core';
import {
  HttpClient,
  HttpEvent,
  HttpHandler,
  HttpHeaders,
  HttpRequest,
  HttpXsrfTokenExtractor
} from "@angular/common/http";
import {BaseService} from "../base.service";
import {Observable } from "rxjs";
import {catchError} from "rxjs/operators";
import {EmailModel} from "../../models/email.model";

@Injectable({
  providedIn: 'root'
})
export class EmailService extends BaseService {

  constructor(private http: HttpClient) {
    super();
  }

  send(model: EmailModel): Observable<any> {

    return this.http.post(`${this.url}/api/Email`, model, {
      headers: this.headers
    }).pipe(
      catchError(this.handleError)
    );
  }
}
