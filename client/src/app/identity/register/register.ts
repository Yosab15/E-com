import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { IdentityService } from '../identityService';
import { ToastrService } from 'ngx-toastr';
import { Router } from '@angular/router';

@Component({
  selector: 'app-register',
  standalone: false,
  templateUrl: './register.html',
  styleUrl: './register.scss',
})
export class Register implements OnInit {
  formGroup: FormGroup;
  constructor(
    private fb: FormBuilder,
    private _service: IdentityService,
    private toast:ToastrService,
    private router : Router
  ) {} //form bider
  ngOnInit(): void {
    this.formValidation();
  }

  formValidation() {
    this.formGroup = this.fb.group({
      UserName: ['', [Validators.required, Validators.minLength(6)]],
      email: ['', [Validators.required, Validators.email]],
      DisplayName: ['', [Validators.required]],
      password: [
        '',
        [
          Validators.required,
          Validators.pattern(
            /^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/,
          ),
        ],
      ],
    });
  }

  get _Username() {
    return this.formGroup.get('UserName');
  }
  get _email() {
    return this.formGroup.get('email');
  }
  get _DisplayName() {
    return this.formGroup.get('DisplayName');
  }
  get _password() {
    return this.formGroup.get('password');
  }

  Submit() {
    if (this.formGroup.valid) {
      this._service.register(this.formGroup.value).subscribe({
        next:(value)=> {
          this.toast.success("Register success , please confierm your email",'success'.toUpperCase());
          this.router.navigateByUrl('Account/Login');
        },
        error:(err:any)=> {
          console.log(err);
          this.toast.error(err.error.message,'error'.toUpperCase())
        },
      });
    }
  }
}
