import { Injectable } from '@angular/core';
import { environment } from '../../environments/environment.development';
import { HttpClient } from '@angular/common/http';
import { Delivery } from '../shared/Models/Delivery';
import { ICreatOrder, IOrder } from '../shared/Models/Order';

@Injectable({
  providedIn: 'root',
})
export class CheckoutService {


  baseURL= environment.baseURL;


  constructor( private http: HttpClient ) { }

  updateAddress(form:any){
    return this.http.put(this.baseURL+"Account/update-address",form);

    ///api/Account/update-address
  }
  getAddress(){

    return this.http.get(this.baseURL+"Account/get-address-for-user");
  }
  getDeliveryMethod(){
    return this.http.get<Delivery[]>(this.baseURL+"Orders/get-delivery")
    ///api/Orders/get-delivery
  }
  CreateOrder(order:ICreatOrder){

    return this.http.post<IOrder>(this.baseURL+"Orders/creat-order",order)



  }

}
