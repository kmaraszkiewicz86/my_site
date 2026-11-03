import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ResumeResponse } from '../models/resume.model';
import { ContactResponse } from '../models/contact.model';

@Injectable({
  providedIn: 'root'
})
export class ContactService {
  private readonly _apiUrl = 'https://localhost:44304/api/Contact'

  constructor(private _http: HttpClient) {}

  getAll$(): Observable<ContactResponse> {
    return this._http.get<ContactResponse>(this._apiUrl);
  }
}
