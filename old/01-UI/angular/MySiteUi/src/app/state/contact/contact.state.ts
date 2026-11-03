import { Observable, catchError, tap, throwError } from 'rxjs';
import { Injectable } from "@angular/core";
import { Action, Selector, State, StateContext } from "@ngxs/store";
import { ContactStateActions as Actions } from "./contact.actions";
import { ContactResponse } from '../../models/contact.model';
import { ContactService } from '../../services/contact.service';


interface ContactStateModel {
  data: ContactResponse | null
}

@State<ContactStateModel>({
  name: 'ContactState',
  defaults: {
    data: null
  }
})
@Injectable()
export class ContactState {

  constructor(private readonly _service: ContactService) { }

  @Selector()
  static data(state: ContactStateModel): ContactResponse | null {
    return state.data;
  }

  @Action(Actions.LoadContactData)
  loadContactData(ctx: StateContext<ContactStateModel>): Observable<any> {
    return this._service.getAll$().pipe(
      tap((data: ContactResponse) => {
        ctx.patchState({
          data
        });
      }),
      catchError(_ => {
        ctx.patchState({
          data: null
        })

        return throwError(() => new Error('Error loading About data'));
      })
    )
  }
}
