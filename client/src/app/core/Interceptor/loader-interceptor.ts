import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { LoadingService } from '../services/loading';
import { delay, finalize } from 'rxjs';

export const loaderInterceptor: HttpInterceptorFn = (req, next) => {
  let loadingService = inject(LoadingService);
  loadingService.Loading();

  return next(req).pipe(

    delay(1000),
    finalize(() =>{
    loadingService.hideLoader();
  }));
};
