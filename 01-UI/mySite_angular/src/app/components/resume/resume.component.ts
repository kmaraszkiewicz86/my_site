import { Component, OnInit } from '@angular/core';
import { Resume } from 'src/app/models/resume';
import { ResumeService } from 'src/app/services/resume/resume.service';

@Component({
  selector: 'app-resume',
  templateUrl: './resume.component.html'
})
export class ResumeComponent implements OnInit {

  resumeData: Resume;

  constructor(private service: ResumeService) { }

  ngOnInit(): void {
    this.service.getAll().subscribe((items: Resume[]) => {
      this.resumeData = items[0];
    })
  }
}
