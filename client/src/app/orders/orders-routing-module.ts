import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { OrderComponent } from './order-component/order-component';
import { OrderItemComponent } from './order-item-component/order-item-component';

const routes: Routes = [

  {path : '',component:OrderComponent},
  {path :'item',component:OrderItemComponent},
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class OrdersRoutingModule { }
