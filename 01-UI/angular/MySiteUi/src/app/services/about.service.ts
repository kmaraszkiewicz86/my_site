import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { About } from '../models/about.model';

@Injectable({
  providedIn: 'root'
})
export class AboutService {
  private readonly _apiUrl = 'https://localhost:44304/api/BasicData'

  constructor(private _http: HttpClient) {}

  getAll$(): Observable<About> {
    return this._http.get<About>(this._apiUrl);
  }
}
