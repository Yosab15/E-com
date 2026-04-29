import { Component, Input } from '@angular/core';

import { IProduct } from '../../shared/Models/Product';
import { BasketService } from '../../basket/BasketService';



@Component({

  selector: 'app-shop-item',

  standalone: false,

  templateUrl: './shop-item.html',

  styleUrl: './shop-item.scss',

})

export class ShopItem {
  constructor(private _Service:BasketService){}

  @Input() product: IProduct;

  getImageUrl(imageName: string): string {
  const encoded = imageName
    .split('/')
    .map(segment => encodeURIComponent(segment))
    .join('/');
  return `https://localhost:44378${encoded}`;
}

  SetBasketValue(){
    this._Service.addItemToBasket(this.product)
  }

}

