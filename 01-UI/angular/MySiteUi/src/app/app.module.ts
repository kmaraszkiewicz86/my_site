import { NgModule } from '@angular/core';
import { HttpClientModule } from '@angular/common/http';
import { BrowserModule } from '@angular/platform-browser';
import { NgxsModule } from '@ngxs/store';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { NavigationMenuComponent } from './features/Navigation/navigation-menu/navigation-menu.component';
import { AboutComponent } from './features/about/about.component';
import { ContactComponent } from './features/contact/contact.component';
import { LoadingPageComponent } from './features/loading-page/loading-page.component';
import { EmailFormComponent } from './features/email-form/email-form.component';
import { ResumeComponent } from './features/resume/resume.component';
import { NotFoundComponent } from './features/not-found/not-found.component';
import { AboutState } from './state/about/about.state';
import { ResumeState } from './state/resume/resume.state';
import { ContactState } from './state/contact/contact.state';

@NgModule({
  declarations: [
    AppComponent,
    NavigationMenuComponent,
    AboutComponent,
    ContactComponent,
    LoadingPageComponent,
    EmailFormComponent,
    ResumeComponent,
    NotFoundComponent
  ],
  imports: [
    NgxsModule.forRoot([
        AboutState,
        ResumeState,
        ContactState
      ]),
    BrowserModule,
    AppRoutingModule,
    HttpClientModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }
