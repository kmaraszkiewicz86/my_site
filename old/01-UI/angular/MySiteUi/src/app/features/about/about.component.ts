import { Subscription, filter, take,  } from 'rxjs';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { Store } from '@ngxs/store';
import { AboutStateActions } from 'src/app/state/about/about.actions';
import { AboutState } from 'src/app/state/about/about.state';
import { About } from 'src/app/models/about.model';

@Component({
  selector: 'app-about',
  templateUrl: './about.component.html',
  styleUrls: ['./about.component.css']
})
export class AboutComponent implements OnInit, OnDestroy {
  data: About | null = null;
  private _subscriptions: Subscription[] = [];

  constructor(private readonly _store: Store) { }

  ngOnInit(): void {
    this._store.dispatch(new AboutStateActions.LoadAboutData());

    this._subscriptions.push(
      this._store.select(AboutState.data)
        .pipe(
          filter((data: About | null) => data != undefined && data != null),
          take(1)
        )
        .subscribe((data: About | null) => {
          this.data = data;
      }));
  }

  ngOnDestroy(): void {
    this._subscriptions.forEach(subscription => subscription.unsubscribe());
  }
}
