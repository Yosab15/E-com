import { Component, Input, OnInit } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { CheckoutService } from '../CheckoutService';


@Component({
  selector: 'app-address',
  standalone: false,
  templateUrl: './address.html',
  styleUrl: './address.scss',
})
export class Address implements OnInit  {
  @Input()address:FormGroup
  canEdit=false;



  constructor(private _Service:CheckoutService){}
  ngOnInit(): void {
    this._Service.getAddress().subscribe({
      next:(value)=> {
        this.address.patchValue(value);

      },error(err) {
        console.log(err);

      },

    })
  }
  UpdateAddress(){
    if (this.address.valid) {
        this._Service.updateAddress(this.address.value).subscribe({

          next(value) {


          },error(err) {
            console.log(err);


          },

        })

    }
  }

}
