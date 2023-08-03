import { Observable, catchError, tap, throwError } from 'rxjs';
import { Injectable } from "@angular/core";
import { About } from "../models/about.model";
import { Action, Selector, State, StateContext } from "@ngxs/store";
import { AboutStateActions as Actions } from "./about.actions";
import { AboutService } from '../services/about.service';


export interface AboutStateModel {
  data: About | null
}

@State<AboutStateModel>({
  name: 'AboutState',
  defaults: {
    data: null
  }
})
@Injectable()
export class AboutState {

  constructor(private readonly _service: AboutService) { }

  @Selector()
  static data(state: AboutStateModel): About | null {
    return state.data;
  }

  @Action(Actions.LoadAboutData)
  loadAboutData(ctx: StateContext<AboutStateModel>): Observable<any> {
    return this._service.getAll$().pipe(
      tap((data: About) => {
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
