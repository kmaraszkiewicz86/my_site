import { Component } from '@angular/core';
import {BaseComponent} from "../BaseComponent";

@Component({
  selector: 'app-about-me',
  templateUrl: `./about-me.component.html`
})
export class AboutMeComponent extends BaseComponent {

  get mainRolesNames() {
    return this.personalData.mainRoles.map(p => p.name).join(", ");
  }

}
