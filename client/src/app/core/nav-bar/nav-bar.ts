import { Component, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { BasketService } from '../../basket/BasketService';
import { Observable } from 'rxjs';
import { IBasket } from '../../shared/Models/Basket';

@Component({
  selector: 'app-nav-bar',
  standalone: false,
  templateUrl: './nav-bar.html',
  styleUrl: './nav-bar.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class NavBar implements OnInit {
  count: Observable<IBasket | null>;

  constructor(private basketService: BasketService) {
    this.count = this.basketService.Basket$;
  }



  ngOnInit(): void {
  if (typeof window !== 'undefined') {
    const basketId = localStorage.getItem('basketId');
    if (basketId) {
      this.basketService.GetBasket(basketId).subscribe({
        next: (value) => {
          console.log(value);
        },
        error: (err) => {
          console.log(err);
        },
      });
    }
  }
}

  visibale: boolean = false;

  ToggleDropDown() {
    this.visibale = !this.visibale;
  }
}
