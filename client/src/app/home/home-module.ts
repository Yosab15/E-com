import {  CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Home } from './home';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatBadgeModule } from '@angular/material/badge';
import { RouterModule } from '@angular/router';


@NgModule({
  declarations: [
    Home
  ],
  imports: [
    CommonModule,
    MatIconModule,
    MatButtonModule,
    MatBadgeModule,
    RouterModule
  ],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],

  exports:[
    Home
  ]
  
})
export class HomeModule { }
