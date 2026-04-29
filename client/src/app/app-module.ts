import { NgModule, provideBrowserGlobalErrorListeners } from '@angular/core';
import { BrowserModule, provideClientHydration, withEventReplay } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing-module';
import { App } from './app';
import { CoreModule } from './core/core-module';
import { SharedModule } from './shared/shared-module';
import { HTTP_INTERCEPTORS, provideHttpClient, withInterceptors, withInterceptorsFromDi } from '@angular/common/http';
import { ShopModule } from './shop/shop-module';
import { HomeModule } from './home/home-module';
import { RouterLink } from '@angular/router';
import { NgxSpinnerModule } from 'ngx-spinner';
import { loaderInterceptor } from './core/Interceptor/loader-interceptor';
import { ToastrModule } from 'ngx-toastr';
import { credentialsInterceptor } from './core/Interceptor/credentials-interceptor';
import { MatIcon } from "@angular/material/icon";


@NgModule({
  declarations: [
    App,
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    CoreModule,
    HomeModule,
    ShopModule,
    RouterLink,
    NgxSpinnerModule,
    ToastrModule.forRoot({
        closeButton: true,
        progressBar: true,
        countDuplicates: true,
        positionClass: 'toast-top-right',
        timeOut: 1500,
    }),

],
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideClientHydration(),
    provideHttpClient(withInterceptorsFromDi(), withInterceptors([loaderInterceptor])),
    // provideClientHydration(withEventReplay()),
    {provide:HTTP_INTERCEPTORS,useClass:credentialsInterceptor,multi:true},

  ],
  bootstrap: [App],
  
})
export class AppModule { }
