import { HttpHeaders, HttpErrorResponse } from '@angular/common/http';
import { throwError } from "rxjs";

export class BaseService {
   //protected url = "http://localhost:4200";
  //protected url = "http://mysite.kmaraszkiewicz86.pl";
  protected url = "http://localhost:5000";


  protected headers = new HttpHeaders()
      .set('content-type', 'application/json')
      .set('Access-Control-Allow-Origin', '*')
      .set('Allow', 'GET, POST, PUT, DELETE');

  protected handleError(error: HttpErrorResponse) {
    if (error.error instanceof ErrorEvent) {
      console.error('An error occurred:', error.error.message);
    } else {
      console.error(
        `Backend returned code ${error.status}, ` +
        `body was: ${error.error}`);
    }
    return throwError(
      `Backend returned code ${error.status}, ` +
      `body was: ${error.error}`);
  }
}
