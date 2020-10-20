import { Injectable } from '@angular/core';
import { PersonalData } from 'src/app/models/personal-data.model';

@Injectable({
  providedIn: 'root'
})
export class PersonalDataService {

  constructor() { }

  getData(): PersonalData {
    return {
      mainRoles: [
        ".net Developer",
        "Web developer"
      ],
      mainDescription: "I am Web and .NET Developer",
      descriptionParagraphs: [
        "My main programming section is .NET programming language. I love to work with ASP.NET Core framework using Entity Framework or nHibernate Frameworks as database frameworks.",
        "I create web sites using Javascript framework like Angular that I extend with JQuery and Bootstrap frameworks",
        "My next programming language that I want to include to my services is IOS developing for build apps for mobile phones"
      ],
      photoPath: "assets/main_photo.jpg",
      cvPath: "",
      age: 34,
      residance: "Poland",
      addres: "Poznan",
      email: "kmaraszkiewicz86@gmail.com",
      phone: "+48 693 699 809",
      gitHub: "https://github.com/kmaraszkiewicz86",
      linkedIn: "https://www.linkedin.com/in/krzysztof-maras-86b02a67",
      serviceModels: [{
        title: ".NET Developer",
        description: "It's my main programming that I love to develop with.",
        iconName: "pe-7s-config"
      },{
        title: "Web Developer",
        description: "I develop using JQuery, Typescript and Angular framework and ASP.NET Core as Web API service",
        iconName: "pe-7s-browser"
      },{
        title: "IOS Developer",
        description: "I have started creating apps for IOS mobile device for 1 year.",
        iconName: "pe-7s-phone"
      }]
    }
  }
}
