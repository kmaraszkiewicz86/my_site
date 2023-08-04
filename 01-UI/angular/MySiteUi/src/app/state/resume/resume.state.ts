import { Observable, catchError, tap, throwError } from 'rxjs';
import { Injectable } from '@angular/core';
import { ResumeResponse } from '../../models/resume.model';
import { Action, Selector, State, StateContext } from '@ngxs/store';
import { ResumeStateActions as Actions } from './resume.actions';
import { ResumeService } from '../../services/resume.service';

interface ResumeStateModel {
  data: ResumeResponse | null
}

@State<ResumeStateModel>({
  name: 'ResumeState',
  defaults: {
    data: null
  }
})
@Injectable()
export class ResumeState {

  constructor(private readonly _service: ResumeService) { }

  @Selector()
  static data(state: ResumeStateModel) : ResumeResponse | null {
    return state.data;
  }

  @Action(Actions.LoadResumeData)
  loadResumeData(ctx: StateContext<ResumeStateModel>): Observable<any> {
    return this._service.getAll$().pipe(
      tap((data: ResumeResponse) => {
        ctx.patchState({
          data
        });
      }),
      catchError(_ => {
        ctx.patchState({
          data: null
        })

        return throwError(() => new Error("Error loading resume data from api"));
      })
    )
  }
}
