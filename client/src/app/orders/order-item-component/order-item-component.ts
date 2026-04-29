import { Component, OnInit, signal } from '@angular/core';
import { IOrder } from '../../shared/Models/Order';
import { ActivatedRoute } from '@angular/router';
import { OrdersService } from '../OrdersService';

@Component({
  selector: 'app-order-item-component',
  standalone: false,
  templateUrl: './order-item-component.html',
  styleUrl: './order-item-component.scss',
})
export class OrderItemComponent implements OnInit {
  order = signal<IOrder | null>(null);
  id: number = 0;

  get orderData() {
    return this.order();
  }
  constructor(private route: ActivatedRoute,
    private _service:OrdersService
  ) {}
  ngOnInit(): void {

      this.route.queryParams.subscribe((param) => {
      this.id = param['id'];
    });
    this._service.getCurrentOrderForUser(this.id).subscribe({

      next :response=>{
        this.order.set(response);
      },error:err=>{
        console.log(err);
      }

    })


  }



  getImageUrl(imageName: string): string {

    return `https://localhost:44378${imageName}`;

  }
}
