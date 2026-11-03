import { Subscription, filter, take } from 'rxjs';
import { Component, OnInit } from '@angular/core';
import { ResumeResponse } from 'src/app/models/resume.model';
import { Store } from '@ngxs/store';
import { ResumeStateActions } from '../../state/resume/resume.actions'
import { ResumeState } from '../../state/resume/resume.state'


@Component({
  selector: 'app-resume',
  templateUrl: './resume.component.html',
  styleUrls: ['./resume.component.css']
})
export class ResumeComponent implements OnInit {

  data: ResumeResponse | null = null;
  private _subscriptions: Subscription[] = [];

  constructor(private readonly _store: Store) {
    console.log('ResumeComponent');
  }

  ngOnInit(): void {
    this._store.dispatch(new ResumeStateActions.LoadResumeData());

    this._subscriptions.push(
      this._store.select(ResumeState.data)
      .pipe(
        filter((data: ResumeResponse | null) => data != undefined && data != null),
        take(1)
      )
      .subscribe((data: ResumeResponse | null) => {
        this.data = data
      })
    )
  }
}
