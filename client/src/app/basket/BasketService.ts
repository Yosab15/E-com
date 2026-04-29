import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BehaviorSubject, map } from 'rxjs';
import { IBasket, IBasketItem, IBasketTotal } from '../shared/Models/Basket';
import { IProduct } from '../shared/Models/Product';
import { Basket } from '../shared/Models/Basket';
import { Delivery } from '../shared/Models/Delivery';
import { environment } from '../../environments/environment.development';
import { ToastrService } from 'ngx-toastr';



@Injectable({
  providedIn: 'root',
})
export class BasketService{
    constructor(private http: HttpClient,private toast:ToastrService) {}
  BaseURL=environment.baseURL;
  //https://localhost:44378/api/Baskets/get-basket-item/basket1
  private basketSource=new BehaviorSubject<IBasket>(null);
  Basket$ =this.basketSource.asObservable();
  private basketSourceTotal = new BehaviorSubject<IBasketTotal>(null);
  basketTotal$=this.basketSourceTotal.asObservable();
  shipPrice:number =0;

  setShippingPrice(delivery:Delivery){

    this.shipPrice=delivery.price;
    this.calcualteTotal()
  }




  deleteBasket(){
    this.basketSource.next(null);
    this.basketSourceTotal.next(null);
    localStorage.removeItem('basketId');
  }

  calcualteTotal(){
    const basket=this.GetCurrentValue();
    const shipping=this.shipPrice;
    const subtotal=basket.basketItems.reduce((a,c)=>{
      return (c.price * c.quantity) + a
    },0)
    const total=shipping+subtotal;
    this.basketSourceTotal.next({shipping,subtotal,total})
  }



  GetBasket(id : string){
    return this.http.get(this.BaseURL+'Baskets/get-basket-item/'+id).pipe(
        map((value:IBasket)=>{
          this.basketSource.next(value)

          this.calcualteTotal()
          return value;
        })
      )
  }

  SetBasket(basket:IBasket): void {
    if (!basket) {
      console.error('Cannot update basket: basket is null');
      return;
    }

    if (!basket.id) {
      console.error('Cannot update basket: basket.id is null or empty');
      return;
    }

    // Create a clean payload to send
    const cleanBasket = {
      id: basket.id,
      basketItems: (basket.basketItems || []).map(item => ({
        id: item.id,
        name: item.name || '',
        Description: item.Description || '',
        image: item.image || '',
        quantity: item.quantity || 1,
        price: parseFloat((item.price || 0).toFixed(2)),
        category: item.category || ''
      }))
    };

    // Validate the payload before sending
    if (!cleanBasket.basketItems || cleanBasket.basketItems.length === 0) {
      console.error('Cannot update basket: no basket items');
      return;
    }

    for (const item of cleanBasket.basketItems) {
      if (!item.id || item.id <= 0) {
        console.error('Invalid basket item: missing or invalid id', item);
        return;
      }
      if (!item.name || item.name.trim() === '') {
        console.error('Invalid basket item: missing name', item);
        return;
      }
      if (!item.quantity || item.quantity <= 0) {
        console.error('Invalid basket item: invalid quantity', item);
        return;
      }
      if (!item.price || item.price < 0) {
        console.error('Invalid basket item: invalid price', item);
        return;
      }
    }

    const headers = {
      'Content-Type': 'application/json',
      'Accept': 'application/json'
    };

    this.http.post(this.BaseURL+'Baskets/update-basket', cleanBasket, { headers }).subscribe({
      next:(value:IBasket)=>{
        this.basketSource.next(value);
        this.calcualteTotal();
        
      },
      error(err){
        console.error('Error updating basket:', err);
        console.error('Error status:', err.status);
        console.error('Error message:', err.message);
        if (err.error) {
          console.error('Server error details:', err.error);
          if (err.error.errors) {
            console.error('Validation errors:', err.error.errors);
            console.error('ClientSecret errors:', err.error.errors.ClientSecret);
            console.error('PaymentIntentId errors:', err.error.errors.PaymentIntentId);
          }
        }
      },

    })
  }
  GetCurrentValue(){
    return this.basketSource.value;
  }
  addItemToBasket(product:IProduct,quantity:number=1){
    const itemToAdd:IBasketItem=this.MapProductToBasketItem(product,quantity)
    let basket = this.GetCurrentValue()

    if (basket == null || basket.id==null) {
        basket=this.CreateBasket();
    }
    basket.basketItems = this.AddOrUpdate(basket.basketItems,itemToAdd,quantity)
    this.toast.success(" add to basket successfully ","SUCCESS")
    return this.SetBasket(basket)
  }


  private AddOrUpdate(basketItems: IBasketItem[], itemToAdd: IBasketItem, quantity: number): IBasketItem[] {

    const index=basketItems.findIndex(i=>i.id===itemToAdd.id)
    if (index==-1) {
        itemToAdd.quantity = quantity;
        basketItems.push(itemToAdd);
    }else{
      basketItems[index].quantity += quantity;
    }
    return basketItems;

  }


  private CreateBasket(): IBasket {
    const basket=new Basket();
    localStorage.setItem('basketId',basket.id)
    return basket;
  }

  private MapProductToBasketItem(product: IProduct, quantity: number): IBasketItem {
    return {
      id:product.id,
      category: product.categoryName,
      image: product.photos[0].imageName,
      name: product.name,
      price:product.newPrice,
      quantity: quantity,
      Description:product.description
    }
  }
  incrementBasketItemQuantity(item: IBasketItem) {
    const basket = this.GetCurrentValue();
    const itemIndex=basket.basketItems.findIndex(i=>i.id===item.id);
    basket.basketItems[itemIndex].quantity++;
    this.SetBasket(basket);

  }
  DecrementBasketItemQuantity(item: IBasketItem) {
    const basket = this.GetCurrentValue();
    const itemIndex=basket.basketItems.findIndex(i=>i.id===item.id);
    if (basket.basketItems[itemIndex].quantity > 1) {
      basket.basketItems[itemIndex].quantity--;
      this.SetBasket(basket);
    }else{
      this.removeItemFromBasket(item);

    }

  }
  removeItemFromBasket(item: IBasketItem) {
    const basket = this.GetCurrentValue();
    if(basket.basketItems.some(i=>i.id===item.id)){
      basket.basketItems=basket.basketItems.filter(i=>i.id!==item.id);
      if (basket.basketItems.length>0) {
        this.SetBasket(basket);
    }
    else{
      this.DeleteBasketItem(basket)
    }
  }
  }
  DeleteBasketItem(basket: IBasket) {
    ///api/Baskets/delete-basket-item/{id}
    return this.http.delete(this.BaseURL+'Baskets/delete-basket-item/'+basket.id)
    .subscribe({
      next:(value)=>{
        this.basketSource.next(null);
        localStorage.removeItem('basketId');

      },error(err){
        console.log(err);
      }
    })


  }


}
