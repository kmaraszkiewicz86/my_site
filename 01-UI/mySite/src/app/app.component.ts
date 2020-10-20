import {Component, OnInit } from '@angular/core';
import {AntiForgeryTokenService} from "./services/anti-forgery-token/anti-forgery-token.service";

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html'
})
export class AppComponent implements OnInit {

  constructor() { }

  ngOnInit(): void {
  }
}
