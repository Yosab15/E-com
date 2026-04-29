import { AfterViewInit, Component } from '@angular/core';
import { ActiveAccount } from '../../shared/Models/ActiveAccount';
import { ActivatedRoute, Router } from '@angular/router';
import { IdentityService } from '../identityService';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-active',
  standalone: false,
  templateUrl: './active.html',
  styleUrl: './active.scss',
})
export class Active implements AfterViewInit {
  activeParam= new ActiveAccount()
  constructor(
    private router: ActivatedRoute,
    private _service: IdentityService,
    private _toast: ToastrService,
    private rout:Router
  ) {}
  ngAfterViewInit(): void {
    this.router.queryParams.subscribe((param) => {
      this.activeParam.email = param['email'];
      this.activeParam.token = param['code'];
    });
    this._service.active(this.activeParam).subscribe({
      next:(value)=> {
      
        this._toast.success("your account is active now","SUCCESS");
        this.rout.navigateByUrl('Account/Login');

      },
      error:(err)=> {
        console.log(err);
        this._toast.error("your account is not active , token is expired","ERROR")
      },
    })
  }
}
