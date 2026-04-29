import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../environments/environment.development';
import { ActiveAccount } from '../shared/Models/ActiveAccount';
import { ResetPassword } from '../shared/Models/ResetPassword';

@Injectable({
  providedIn: 'root',
})
export class IdentityService{
  baseURL=environment.baseURL
    constructor(private http:HttpClient){}



    register(form:any){
      return  this.http.post(this.baseURL+"Account/Register",form)
    }
    active(param:ActiveAccount){
      return  this.http.post(this.baseURL+"Account/active-account",param)
    }
    
    login(form:any){

      return  this.http.post(this.baseURL+"Account/Login",form)
    }
    forgetPassword(email:string){
      return  this.http.get(this.baseURL+`Account/send-email-forget-password?email=${email}`)
      ///api/Account/send-email-forget-password
    }
    ResetPassword(param: ResetPassword){
      return this.http.post(this.baseURL+"Account/reset-password",param)
      ///api/Account/reset-password
    }



}
