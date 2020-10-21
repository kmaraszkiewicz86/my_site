import { Directive, OnInit } from '@angular/core';
import { PersonalData } from 'src/app/models/personal-data.model';
import { PersonalDataService } from 'src/app/services/personal-data/personal-data.service';

@Directive()
export class BaseComponent implements OnInit{

  public personalData: PersonalData;

  constructor(private service: PersonalDataService) {
  }

  ngOnInit(): void {
    this.getAll();
  }

  protected getAll() {
    this.service.getData().subscribe((personalDataItems: PersonalData[]) => {
      this.personalData = personalDataItems[0];
    })
  }
}
