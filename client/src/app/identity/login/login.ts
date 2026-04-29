import { Component, OnInit } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { IdentityService } from '../identityService';
import { Router } from '@angular/router';
import {  ToastrService } from 'ngx-toastr';


@Component({
  selector: 'app-login',
  standalone: false,
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class Login implements OnInit {
  formGroup: FormGroup;
  emailModel :string='';
  // passwordModel :string='';
  constructor(
    private fb: FormBuilder,
    private _service: IdentityService,
    private rout: Router,
    private toast:ToastrService
  ) {}
  ngOnInit(): void {
    this.formValidation();
  }

  formValidation() {
    this.formGroup = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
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
  get _email() {
    return this.formGroup.get('email');
  }
  get _password() {
    return this.formGroup.get('password');
  }
  Submit() {
    if (this.formGroup.valid) {
      this._service.login(this.formGroup.value).subscribe({
        next:(value)=> {
          this.toast.success('Login successfully','SUCCESS')
          this.rout.navigateByUrl('');
        },
        error: (err) => {
          const apiMessage = err?.error?.message ?? err?.error?.Message;
          const message = apiMessage ?? 'Login failed';
          this.toast.error(message, 'ERROR');
        },
      });
    }
  }
  SendEmailForgetPassword(){

    if (!this.emailModel || this.emailModel.trim() === '') {
      alert('Please enter your email address');
      return;
    }

    this._service.forgetPassword(this.emailModel).subscribe({
      next: (value) => {

        this.rout.navigateByUrl(`Account/reset-password?email=${this.emailModel}`);
      },
      error: (err) => {
        console.error('Error sending email:', err);
        alert('Error sending email. Please try again.');
      },
    })
  }
}
