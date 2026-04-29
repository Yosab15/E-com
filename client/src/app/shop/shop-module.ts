import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { Shop } from './shop';
import { ShopItem } from './shop-item/shop-item';
import { SharedModule } from '../shared/shared-module';
import { ProductDetails } from './product-details/product-details';
import { AppRoutingModule } from "../app-routing-module";
import { NgxImageZoomModule } from 'ngx-image-zoom';
import { ShopRoutingModule } from './shop-routing-module';



@NgModule({
  declarations: [
    Shop,
    ShopItem,
    ProductDetails
  ],
  imports: [
    CommonModule,
    ShopRoutingModule,
    HttpClientModule,
    SharedModule,
    // AppRoutingModule,
    NgxImageZoomModule,
],exports:[

  ]
})
export class ShopModule { }
