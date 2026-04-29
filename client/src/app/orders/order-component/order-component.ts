import { Component, OnInit, signal } from '@angular/core';
import { IOrder, IOrderItem } from './../../shared/Models/Order';
import { OrdersService } from '../OrdersService';
declare var bootstrap: any;

@Component({
  selector: 'app-order-component',
  standalone: false,
  templateUrl: './order-component.html',
  styleUrl: './order-component.scss',
})
export class OrderComponent implements OnInit{

  orders = signal<IOrder[]>([]);
  UrlImageModel = signal<string[]>([]);
  private modalInstance: any;

  constructor(private _service:OrdersService){}

  ngOnInit(): void {
    this._service.getAllOrdersForUser().subscribe({

      next:res=>{
        this.orders.set(res);

      },
      error:err=>{
        console.log(err);
      }

    })
  }


OpenModal(order:IOrderItem[]){

  this.UrlImageModel.set(order.map(item=>item.mainImage));
  var model=document.getElementById('exampleModalCenter');
  this.modalInstance = new bootstrap.Modal(model);
  this.modalInstance.show();

}
CloseModal(){
  if (this.modalInstance) {
    this.modalInstance.hide();
    // Remove focus from close button when modal is hidden
    document.activeElement instanceof HTMLElement && document.activeElement.blur();
  }
}

  getFirstImageOrderItem(order:IOrderItem[]){
    return order.length>0 ? order[0].mainImage:null;
  }





  getImageUrl(imageName: string): string {

    return `https://localhost:44378${imageName}`;

  }
}
