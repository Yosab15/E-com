import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { CheckoutRoutingModule } from './checkout-routing-module';
import { Checkout } from './checkout/checkout';
import { SharedModule } from '../shared/shared-module';
import { Stepper } from './stepper/stepper';
import{MatInputModule} from '@angular/material/input';
import{MatFormFieldModule} from '@angular/material/form-field';
import{MatButtonModule} from '@angular/material/button';
import{MatStepperModule} from '@angular/material/stepper';
import{MatRadioModule} from '@angular/material/radio';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { Address } from './address/address';
import {  DeliveryComponent } from './delivery/DeliveryComponent';
import { PaymentComponent } from './payment/PaymentComponent';
import { SuccessComponent } from './success/SuccessComponent';






@NgModule({
  declarations: [
    Checkout,
    Stepper,
    Address,
    DeliveryComponent,
    PaymentComponent,
    SuccessComponent

  ],
  imports: [
    CommonModule,
    CheckoutRoutingModule,
    SharedModule,
    MatStepperModule,
    MatInputModule,
    MatFormFieldModule,
    MatButtonModule,
    FormsModule,
    ReactiveFormsModule,
    MatRadioModule
  ],
  exports:[
    Checkout,
    Stepper,
    Address,
    DeliveryComponent,
    PaymentComponent,
    
  ]
})
export class CheckoutModule {

}




