import { Component, OnInit } from '@angular/core';
import {BaseComponent} from "../BaseComponent";
import {PersonalDataService} from "../../services/personal-data/personal-data.service";
import {FormBuilder, FormGroup, Validators } from "@angular/forms";
import {EmailService} from "../../services/email/email.service";

@Component({
  selector: 'app-contact',
  templateUrl: './contact.component.html'
})
export class ContactComponent extends BaseComponent  {

  contactFormGroup: FormGroup;

  isRequested = false;

  messages: string[] = [];

  get name() {
    return this.contactFormGroup.get('name')
  }

  get email() {
    return this.contactFormGroup.get('email');
  }

  get message() {
    return this.contactFormGroup.get('message');
  }

  get isValid() {
    return this.contactFormGroup.valid;
  }

  constructor(private formBuilder: FormBuilder,
    private emailService: EmailService,
    service: PersonalDataService) {
    super(service);
  }

  ngOnInit(): void {
    super.ngOnInit();
    this.contactFormGroup = this.formBuilder.group({
      name: ['', Validators.required],
      email: ['', Validators.compose([Validators.required, Validators.email])],
      message: ['', Validators.required]
    })
  }

  send() {

    this.isRequested = true;

    this.emailService.send({
      name: this.name.value,
      email: this.email.value,
      message: this.message.value
    }).subscribe(_ => {
      this.message.reset();
      this.messages.push("Message sent!");
      this.isRequested = false;
      this.contactFormGroup.reset();
    }, err => {
      this.message.reset();
      this.messages.push(err)
    });
  }
}
