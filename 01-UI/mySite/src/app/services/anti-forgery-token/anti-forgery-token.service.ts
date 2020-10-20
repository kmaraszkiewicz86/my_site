import { Injectable } from '@angular/core';
import { HttpClient } from "@angular/common/http";
import { BaseService } from "../base.service";
import { catchError } from "rxjs/operators";

@Injectable({
  providedIn: 'root'
})
export class AntiForgeryTokenService extends BaseService {

  constructor(private http: HttpClient) {
    super();
  }

  generate() {
    return this.http.post(`${this.url}/api/AntiForgeryToken`, {},  {
      headers: this.headers
    }).pipe(
      catchError(this.handleError)
    )
  }
}
