import { Component, OnInit } from '@angular/core';
import { BasketService } from '../BasketService';
import { IBasket, IBasketItem } from '../../shared/Models/Basket';

@Component({
  selector: 'app-basket',
  standalone: false,
  templateUrl: './basket.html',
  styleUrl: './basket.scss',
})
export class Basket implements OnInit {

  constructor( private basketService:BasketService){}
  basket: IBasket | null = null;

  ngOnInit(): void {
      this.basketService.Basket$.subscribe({
        next:(value)=>{
          this.basket = value
        },
        error(err){
            console.log(err);
        }
      })
  }

  RemoveBasket(item:IBasketItem){
    this.basketService.removeItemFromBasket(item);
  }
  IncrementQuantity(item:IBasketItem){
    this.basketService.incrementBasketItemQuantity(item);
  }
  DecrementQuantity(item:IBasketItem){
    this.basketService.DecrementBasketItemQuantity(item);
  }





  getImageUrl(imageName: string): string {

    return `https://localhost:44378${imageName}`;

  }
}
