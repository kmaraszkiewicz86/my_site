import { Injectable } from '@angular/core';
import { Resume, Education, Expirience } from 'src/app/models/resume';

@Injectable({
  providedIn: 'root'
})
export class ResumeService {

  resumeData: Resume

  constructor() { }

  public getAll(): Resume {
    return {
      yearsOfExpirience: 10,
      education: [{
        startDate: 2006,
        endDate: 2007,
        specializationName: 'Computer Graphics',
        schoolName: 'Apedukacja'
      } as Education,{
        startDate: 2007,
        endDate: 2011,
        specializationName: 'Web Technologies',
        schoolName: 'Collegium Da Vinci',
        descriptionLines: [
          'BBA degree, Course: It specialist'
        ]
      }],
      expirience: [{
        startDate: new Date(2017, 7, 0, 0, 0, 0, 0),
        companyName: 'Cryptomage',
        position: 'C# programmer',
        descriptionLines: [
          'Create application for communication with automatic vehicles to transport materials on factory',
          'Crate wpf, wcf and ASP.NET application for manage flow for this feature',
          'Using Oracle Database to create packages that contains procedures or functions for ssving and retriving data from db',
          'Create Web API RESTful services using MSSql Database',
          'Create automation projects for testing web api, Azure Data Warehouse, Service Fabric projects'
        ],
        usedSkills: 'C#, WPF, WCF, ASP.NET MVC, ASP.NET Core, Oracle, Sql Server, EntityFramework, nHibernate, Visual Studio, NET.CORE, MSSql, Selenium, xUnit, MSTest, Moq'
      } as Expirience,{
        startDate: new Date(2013, 3, 0, 0, 0, 0, 0),
        endDate: new Date(2017, 7, 0, 0, 0, 0, 0),
        companyName: 'PayPro',
        position: '.NET Developer',
        descriptionLines: [
          'Developing and managed application to process transactions. Improved applications to worked with system bank websites'
        ],
        usedSkills: '.NET, C#, Windows Forms, WPF, WCF, Web API, ASP.NET MVC 5, MSSql, Entity Framework, RabbitMQ, Redis, Selenium'
      },{
        startDate: new Date(2012, 9, 0, 0, 0, 0, 0),
        endDate: new Date(2013, 3, 0, 0, 0, 0, 0),
        companyName: 'PBSG',
        position: 'Programmer',
        descriptionLines: [
          'Build and improve web sites based on PHP and Javascript languages'
        ],
        usedSkills: 'C#, WCF, PHP, CakePHP, MySQL, Apache, Javascript, JQuery, Ext Js 4.x, CSS, HTML, Wordpress'
      },{
        startDate: new Date(2012, 3, 0, 0, 0, 0, 0),
        endDate: new Date(2012, 2, 0, 0, 0, 0, 0),
        companyName: 'Status-C',
        position: 'Programmer',
        descriptionLines: [
          'Developing, management and publish applications. Create sms sender service, application to show cpu usage in each host and service to shopping management'
        ],
        usedSkills: 'C#, WCF, PHP, CakePHP, MySQL, Apache, Javascript, JQuery, Ext Js 4.x, CSS, HTML, Wordpress'
      },{
        startDate: new Date(2010, 1, 0, 0, 0, 0, 0),
        endDate: new Date(2012, 10, 0, 0, 0, 0, 0),
        companyName: 'Holicon',
        position: 'Programmer',
        descriptionLines: [
          'Developing and create functionality for web site using PHP and Javascript frameworks'
        ],
        usedSkills: 'PHP, Lithium, ExtJS, PostgreSQL, SQL'
      },{
        startDate: new Date(2010, 6, 0, 0, 0, 0, 0),
        endDate: new Date(2010, 10, 0, 0, 0, 0, 0),
        companyName: 'Kronospan Szczecinek Sp. z o.o',
        position: 'Programmer',
        descriptionLines: [
          'Developing websites in Sharepoint Service 3.0 using EvenReceiver'
        ]
      } as Expirience],
      skills: [
        '.NET, .NET Core (C#)',
        'IOS Development / Swift UIKit',
        'ASP.NET Core',
        'ASP.NET MVC 5',,
        'CocoaPods',
        'Windows Presentation Foundation',
        'WCF',
        'Windows Forms',
        'SQL Server / TSQL',
        'Oracle / PLSQL',
        'Entity Framework',
        'nHibernate',
        'Angular',
        'jQuery',
        'Typescript',
        'Microsoft AZURE',
        'Redis',
        'RabitMQ',
        'SignalR',
        'Swagger',
        'Visual Studio',
        'Rider / Resharper',
        'Windows',
        'MacOs / Unix systems',
        'Docker',
        'Contniuous Integration'
      ]
    }
  }
}
