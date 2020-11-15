import { Injectable } from '@angular/core';
import { Resume } from 'src/app/models/resume';
import { Observable } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { HttpClient } from '@angular/common/http';
import { BaseService } from '../base.service';

@Injectable({
  providedIn: 'root'
})
export class ResumeService extends BaseService {

  resumeData: Resume

  constructor(private http: HttpClient) {
    super();
  }

  public getAll(): Observable<Resume[]> {
    return this.http.get<Resume[]>(`${this.url}/api/Resume`, {
      headers: this.headers
    }).pipe(
      catchError(this.handleError)
    );
  }
}
