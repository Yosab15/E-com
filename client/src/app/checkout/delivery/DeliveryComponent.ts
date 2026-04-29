import { ChangeDetectorRef, Component, Input, OnInit } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { CheckoutService } from '../CheckoutService';
import { Delivery } from '../../shared/Models/Delivery';
import { BasketService } from './../../basket/BasketService';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-delivery',
  standalone: false,
  templateUrl: './delivery.html',
  styleUrls: ['./delivery.scss'],
})
export class DeliveryComponent implements OnInit {
  @Input() delivery!: FormGroup;
  deliveries: Delivery[] | undefined;
  constructor(
    private _service: CheckoutService,
    private _cdr: ChangeDetectorRef,
    private basketService: BasketService,
    private toast:ToastrService
  ) {}
  ngOnInit(): void {
    this._service.getDeliveryMethod().subscribe({
      next: (value) => {
        this.deliveries = value;
        this._cdr.detectChanges();
      },
      error: (err) => {
        console.log(err);
      },
    });
  }



  SetShippingPrice() {
    const delivery = this.deliveries.find((m) => m.id == this.delivery.value.delivery);
    this.basketService.setShippingPrice(delivery);
  }

}
