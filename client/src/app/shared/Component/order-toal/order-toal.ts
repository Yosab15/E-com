import { Component, OnInit } from '@angular/core';
import { IBasketTotal } from '../../Models/Basket';
import { BasketService } from '../../../basket/BasketService';


@Component({
  selector: 'app-order-toal',
  standalone: false,
  templateUrl: './order-toal.html',
  styleUrl: './order-toal.scss',
})
export class OrderToal implements OnInit{
  basketTotals:IBasketTotal
  constructor(private basketService:BasketService  ){}
  ngOnInit(): void {
    this.basketService.basketTotal$.subscribe({
      next:(value)=>{
        this.basketTotals=value

      },
      error(err){
        console.log(err)


      }
    })

  }

}
