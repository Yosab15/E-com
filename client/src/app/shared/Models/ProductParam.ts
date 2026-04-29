import { signal } from "@angular/core";

export class ProductParam{
  CategoryId = signal<number>(0);
  search: string = '';        // ✅ كانت undefined
  SortSelected: string = '';  // ✅ كانت undefined
  pageNumber:number=1
  pageSize:number = 3
}
