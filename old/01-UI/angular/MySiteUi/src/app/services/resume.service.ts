import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ResumeResponse } from '../models/resume.model';

@Injectable({
  providedIn: 'root'
})
export class ResumeService {
  private readonly _apiUrl = 'https://localhost:44304/api/Resume'

  constructor(private _http: HttpClient) {}

  getAll$(): Observable<ResumeResponse> {
    return this._http.get<ResumeResponse>(this._apiUrl);
  }
}
