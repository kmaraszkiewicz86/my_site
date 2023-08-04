import { Subscription, filter, take } from 'rxjs';
import { Component, OnInit, OnDestroy } from '@angular/core';
import { Store } from '@ngxs/store';
import { ContactResponse } from 'src/app/models/contact.model';
import { ContactState } from '../../state/contact/contact.state';
import { ContactStateActions } from '../../state/contact/contact.actions';

@Component({
  selector: 'app-contact',
  templateUrl: './contact.component.html',
  styleUrls: ['./contact.component.css']
})
export class ContactComponent implements OnInit, OnDestroy {
  data: ContactResponse | null = null;
  private _subscriptions: Subscription[] = [];

  constructor(private readonly _store: Store) { }

  ngOnInit(): void {
    this._store.dispatch(new ContactStateActions.LoadContactData());

    this._subscriptions.push(
      this._store.select(ContactState.data)
      .pipe(
        filter((data: ContactResponse | null) => data != undefined && data != null),
        take(1)
      )
      .subscribe((data: ContactResponse | null) => {
        this.data = data
      }));
  }

  ngOnDestroy(): void {
    this._subscriptions.forEach(s => s.unsubscribe());
  }
}
