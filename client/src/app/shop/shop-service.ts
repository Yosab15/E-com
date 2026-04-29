import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { IPagnation } from '../shared/Models/Pagnation';
import { Icategory } from '../shared/Models/Category';
import { ProductParam } from '../shared/Models/ProductParam';
import { IProduct } from '../shared/Models/Product';

@Injectable({
  providedIn: 'root',
})
export class ShopService {
  constructor(private http: HttpClient) {}

  baseURl = 'https://localhost:44378/api/';
  // https://localhost:44378/api/Product/get-all

  getProduct(productParam: ProductParam) {
    let params = new HttpParams()
      .set('pageNumber', String(productParam.pageNumber))
      .set('pageSize', String(productParam.pageSize));
    const categoryId = productParam.CategoryId();
    if (categoryId) params = params.set('CategoryId', String(categoryId));
    if (productParam.SortSelected) params = params.set('Sort', productParam.SortSelected);
    if (productParam.search) params = params.set('Search', productParam.search);
    return this.http.get<IPagnation>(this.baseURl + 'Product/get-all', { params });

    ///api/Product/get-all
  }

  getCategory() {
    return this.http.get<Icategory[]>(this.baseURl + 'Categories/Get-All-category');
  }
  getProductDetalis(id: number) {
    return this.http.get<IProduct>(this.baseURl + 'Product/get-by-id/' + id);
  }
}
