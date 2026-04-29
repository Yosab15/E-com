import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PaginationModule } from 'ngx-bootstrap/pagination';
import { Pagnation } from './Component/pagnation/pagnation';
import { RouterModule } from '@angular/router';
import { OrderToal } from './Component/order-toal/order-toal';


@NgModule({
  declarations: [
    Pagnation,
    OrderToal
  ],
  imports: [
    CommonModule,
    PaginationModule.forRoot(),
    RouterModule


  ],
  exports:[
      PaginationModule,
      Pagnation,
      OrderToal
  ]
})
export class SharedModule { }
