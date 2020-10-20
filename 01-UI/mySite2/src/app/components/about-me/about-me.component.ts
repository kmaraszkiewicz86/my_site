import { Component, OnInit } from '@angular/core';
import { PersonalData } from 'src/app/models/personal-data.model';
import { PersonalDataService } from 'src/app/services/personal-data/personal-data.service';

@Component({
  selector: 'app-about-me',
  templateUrl: './about-me.component.html',
  styleUrls: ['./about-me.component.css']
})
export class AboutMeComponent implements OnInit {

  constructor(private personalDataService: PersonalDataService) { }

  personalData: PersonalData;

  ngOnInit(): void {
    this.getData();
  }

  private getData() {
    this.personalData = this.personalDataService.getData();
  }

}
