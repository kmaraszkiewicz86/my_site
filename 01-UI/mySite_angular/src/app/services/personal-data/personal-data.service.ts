import { Injectable } from '@angular/core';
import { PersonalData } from 'src/app/models/personal-data.model';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { BaseService } from '../base.service';

@Injectable({
  providedIn: 'root'
})
export class PersonalDataService extends BaseService {

  static personalData: PersonalData[] = [];

  constructor(private http: HttpClient) {
    super();
  }

  getData(): Observable<PersonalData[]> {
    return this.http.get<PersonalData[]>(
      `${this.url}/api/PersonalData`, {
        headers: this.headers
      }
    ).pipe(
      catchError(this.handleError)
    )
  }
}
