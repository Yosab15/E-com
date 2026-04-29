import { Component, Input, input, OnInit } from '@angular/core';
import { CheckoutService } from '../CheckoutService';
import { ToastrService } from 'ngx-toastr';
import { BasketService } from '../../basket/BasketService';
import { IBasket } from '../../shared/Models/Basket';
import { ICreatOrder } from '../../shared/Models/Order';
import { FormGroup } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  selector: 'app-payment',
  standalone: false,
  templateUrl: './payment.html',
  styleUrl: './payment.scss',
})
export class PaymentComponent implements OnInit {

  @Input()delivery:FormGroup;
  @Input()Address:FormGroup;

  constructor(
    private _service: CheckoutService,
    private toast: ToastrService,
    private basketService: BasketService,
    private router:Router
  ) {}
  ngOnInit(): void {

  }


  CreateOrder(){
      const basket=this.basketService.GetCurrentValue();
      const order=this.getOrderCreate(basket);
      this._service.CreateOrder(order).subscribe({
        next:(value)=> {

          this.basketService.deleteBasket();
          this.router.navigate(['/checkout/success'],{queryParams:{orderId:value.id}})
          this.toast.success("Order Created Successfully","SUCCESS");

        },error:(err)=> {
            console.log(err);
            this.toast.error("something went wrong","ERROR")
        },


      })
    }
  getOrderCreate(basket: IBasket):ICreatOrder {
    return{
      basketId:basket.id,
      deliveryMethodId:this.delivery.value.delivery,
      shipAddress:this.Address.value

    }
  }



}
