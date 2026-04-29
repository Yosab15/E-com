import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { Checkout } from './checkout/checkout';
import { SuccessComponent } from './success/SuccessComponent';

const routes: Routes = [
  {path:'',component:Checkout},
  {path:'success',component:SuccessComponent},

];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class CheckoutRoutingModule { }
