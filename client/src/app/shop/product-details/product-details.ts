import { Component, OnInit, signal } from '@angular/core';
import { ShopService } from './../shop-service';
import { IProduct } from '../../shared/Models/Product';
import { ActivatedRoute } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { BasketService } from './../../basket/BasketService';

@Component({
  selector: 'app-product-details',
  standalone: false,
  templateUrl: './product-details.html',
  styleUrl: './product-details.scss',
})
export class ProductDetails implements OnInit {
  constructor(
    private shopService: ShopService,
    private route: ActivatedRoute,
    private toast:ToastrService,
    private basketService:BasketService
  ) {}
  quantity: number = 1;
  product = signal<IProduct | null>(null);
  MainImage: string = '';

  ngOnInit(): void {
    this.loadProduct();
  }

  loadProduct() {
    this.shopService
      .getProductDetalis(parseInt(this.route.snapshot.paramMap.get('id') || '0'))
      .subscribe({
        next: (value: IProduct) => {
          this.product.set(value);
          if (value && value.photos && value.photos.length > 0) {
            this.MainImage = value.photos[0].imageName;
          }
        },
        error: (error) => {
          console.error('Error loading product:', error);
          this.product.set(null);
        },
      });
  }
  getImageUrl(imageName: string): string {

    return `https://localhost:44378${imageName}`;

  }
  ReplaceImage(src: string) {
    this.MainImage = src;
  }
  incrementBasket(){
    if (this.quantity < 10) {
      this.quantity++;
      this.toast.success("item has been increment ","SUCCESS")
    }else{
      this.toast.warning("you can't add more than 10 items","Enough")
    }
  }
  DecrementBasket(){
    if (this.quantity > 1) {
      this.quantity--;
      this.toast.warning("item has been Decrement ","SUCCESS")
    }else{
      this.toast.error("you can't Decrement more than 1","ERROR")
    }
  }
  AddToBasket(){
    this.basketService.addItemToBasket(this.product(), this.quantity);
  }
  CaluclatDiscounte(oldPrice:number,newPrice:number):number{
    return parseFloat(
      Math.round(((oldPrice-newPrice)/oldPrice)*100).toFixed(1)
    )

  }
}
