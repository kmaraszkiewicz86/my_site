import { Component, OnInit } from '@angular/core';
import { PersonalDataService } from 'src/app/services/personal-data/personal-data.service';
import { PersonalData } from 'src/app/models/personal-data.model';

@Component({
  selector: 'app-contact',
  templateUrl: './contact.component.html',
  styleUrls: ['./contact.component.css']
})
export class ContactComponent implements OnInit {

  personalData: PersonalData;

  constructor(private personalDataService: PersonalDataService) { }

  ngOnInit(): void {
    this.getData();
  }

  private getData() {
    this.personalData = this.personalDataService.getData();
  }

}
