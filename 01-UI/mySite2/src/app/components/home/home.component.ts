import { Component, OnInit } from '@angular/core';
import { PersonalDataService } from 'src/app/services/personal-data/personal-data.service';
import { PersonalData } from 'src/app/models/personal-data.model';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent implements OnInit {

  constructor(private personalDataService: PersonalDataService) { }

  personalData: PersonalData;

  ngOnInit(): void {
    this.getData();
  }

  private getData() {
    this.personalData = this.personalDataService.getData();
  }

}
