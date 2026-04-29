import { Component, ElementRef, OnInit, signal, ViewChild, viewChild } from '@angular/core';
import { ShopService } from './shop-service';
import { IPagnation } from '../shared/Models/Pagnation';
import { IProduct } from '../shared/Models/Product';
import { Icategory } from '../shared/Models/Category';
import { ProductParam } from '../shared/Models/ProductParam';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-shop',
  standalone: false,
  templateUrl: './shop.html',
  styleUrl: './shop.scss',
})
export class Shop implements OnInit {
  constructor(private shopService:ShopService , private toast:ToastrService){}
  ngOnInit(): void {
    this.productParam.SortSelected=this.SortingOption[0].value
    this.getAllProduct();
    this.getCategory();
  }
product = signal<IProduct[]>([]);
Category= signal<Icategory[]>([]);
TotalCount:number;
productParam=new ProductParam();


  getAllProduct(){
    this.shopService.getProduct(this.productParam).subscribe({
      next:((value:IPagnation) =>{

        this.product.set(value.data)
        this.TotalCount=value.totalCount;
        // this.productParam.pageNumber=value.pageNumber;
        // this.productParam.pageSize=value.pageSize;
        this.toast.success('Products loaded successfully','SUCCESS')


      })

    })
  }

  OnChangePage(event:any){
    this.productParam.pageNumber=event
    this.getAllProduct()
  }



  // Get category


    getCategory(){

      this.shopService.getCategory().subscribe({
      next:((value) =>{

        this.Category.set(value);
      })
      })

    }

    SelectedId(categoryid:number){
      this.productParam.CategoryId.set(categoryid);
      this.productParam.pageNumber = 1;
      this.getAllProduct();


    }

    //sorting by price
    SortingOption=[
      {name:'name', value:'Name'},
      {name:'Price: min-max ', value:'PriceAscn'},
      {name:'Price: max-min', value:'PriceDce'},
    ]

    SortingByPrice(Sort:Event){
      this.productParam.SortSelected=(Sort.target as HTMLInputElement).value;
      this.productParam.pageNumber = 1;
      this.getAllProduct();
    }

    //faltering by word


    OnSearch(Search:string){
      this.productParam.search=Search
      this.productParam.pageNumber = 1;
      this.getAllProduct()
    }
    // @ViewChild('search') searchInput:ElementRef;//Ref to the search input
    // @ViewChild('SortSelected') selected:ElementRef;
    @ViewChild('search') searchInput:ElementRef;//Ref to the search input
    @ViewChild('SortSelected') selected:ElementRef;

    //Rest All Value
    ResetValue(){
      this.productParam.search=''
      this.productParam.SortSelected=''
      this.productParam.CategoryId.set(0)
      this.productParam.pageNumber = 1;

      this.searchInput.nativeElement.value='';
      this.selected.nativeElement.selectedIndex=0;

      this.getAllProduct()
    }

}
