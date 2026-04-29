import { Component, OnInit } from '@angular/core';

import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { IdentityService } from '../identityService';
import { ResetPassword } from './../../shared/Models/ResetPassword';

@Component({
  selector: 'app-reset-password',
  standalone: false,
  templateUrl: './reset-password.html',
  styleUrl: './reset-password.scss',
})
export class ResetPasswordComponent  implements OnInit{
  formGroup:FormGroup
  ResetValue=new ResetPassword()

  constructor( private router:ActivatedRoute,
    private fb:FormBuilder ,
    private _service:IdentityService,
    private rout:Router
  ){}
  ngOnInit(): void {
    this.router.queryParams.subscribe(
      param=>{
        this.ResetValue.email=param['email']
        const rawCode = param['code'];
        if (rawCode) {
          const decoded = decodeURIComponent(rawCode);
          this.ResetValue.token = decoded.replace(/ /g, '+');
        }
      });
      this.formValidation()
  }
  formValidation(){
    this.formGroup=this.fb.group({
      password:[
        '',[
        Validators.required,
        Validators.pattern(/^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/
        ),
        ],
      ],
      confirmPassword:[
        '',
        [
        Validators.required,
        Validators.pattern(/^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/

        ),
        ],
      ],
    },
    {
      validator:this.PasswordMatchValidation
    }
  );
  }

  PasswordMatchValidation(form:FormGroup){
    const passwordControl = form.get('password');
    const confirmPasswordControl = form.get('confirmPassword');

    if (passwordControl?.value===confirmPasswordControl?.value) {
      confirmPasswordControl?.setErrors(null);
    } else {
      confirmPasswordControl?.setErrors({ passwordMismatch: true });
    }


  }


  get _password(){
    return this.formGroup.get('password')
  }
  get _confirmPassword(){
    return this.formGroup.get('confirmPassword')
  }
  Submit(){
      if(this.formGroup.valid){
          this.ResetValue.password=this.formGroup.value.password
          this._service.ResetPassword(this.ResetValue).subscribe({
            next:()=>{
              this.rout.navigateByUrl('Account/Login');
            },
            error(err){
              console.log(err);
            }
          })
      }
  }

}
