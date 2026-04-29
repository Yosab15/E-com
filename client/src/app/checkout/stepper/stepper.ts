import { Component, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';

@Component({
  selector: 'app-stepper',
  standalone: false,
  templateUrl: './stepper.html',
  styleUrl: './stepper.scss',
})
export class Stepper {

  private _formBuilder= inject(FormBuilder);

  Address = this._formBuilder.group({
    FirstName: ['',Validators.required ],
    LastName: ['',Validators.required ],
    street: ['',Validators.required ],
    City: ['',Validators.required ],
    ZipCode: ['',Validators.required ],
    State: ['',Validators.required ],

  });
  DeliveryMethod = this._formBuilder.group({
    delivery: ['',Validators.required ],
  });

}
