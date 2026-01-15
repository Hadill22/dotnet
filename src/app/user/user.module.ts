import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UserRoutingModule } from './user-routing.module';
import { ChooseCoachComponent } from './choose-coach/choose-coach.component';
import { ProfileComponent } from './profile/profile.component';

@NgModule({
  declarations: [
    ChooseCoachComponent,
    ProfileComponent
  ],
  imports: [
    CommonModule,
    UserRoutingModule
  ]
})
export class UserModule { }