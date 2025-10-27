import { Component, OnInit } from '@angular/core';
import { ProductsService } from '../../services/products.service';
import { Product } from '../../classes/Product';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ProductComponent } from "../product/product.component";
import { Category } from '../../classes/Category';
import { CategoryService } from '../../services/category.service';
import { FormsModule } from '@angular/forms';
import { Manufacturer } from '../../classes/Manufacturer';
import { ProductStatus } from '../../classes/ProductStatus';
import { ProductStatusService } from '../../services/product-status.service';
import { ManufacturerService } from '../../services/manufacturer.service';
import { NgxSliderModule } from '@angular-slider/ngx-slider';
import { Options } from '@angular-slider/ngx-slider';
import { AuthService } from '../../services/auth.service';
import { CartService } from '../../services/cart.service';


@Component({
  selector: 'app-products',
  imports: [
    RouterModule,
    CommonModule,
    ProductComponent,
    FormsModule,
    NgxSliderModule
  ],
  templateUrl: './products.component.html',
  styleUrls: ['./products.component.css'],
  standalone: true
})
export class ProductsComponent implements OnInit {

  allProducts: Product[] = [];
  allCategory: Category[] = [];
  allManufacturers: Manufacturer[] = [];
  allStatuses: ProductStatus[] = [];

  minValue: number = 0;
  maxValue: number = 10000;
  sliderOptions: Options = {
    floor: 0,
    ceil: 10000,
    step: 10,
    translate: (value: number): string => `${value} ₪`
  };

  filterParams = {
    productStatusId: 0,
    manufacturerId: 0
  };
  sortBy: 'priceAsc' | 'priceDesc' | 'nameAsc' | 'nameDesc' | '' = '';

  constructor(
    public sProducts: ProductsService,
    public sCategory: CategoryService,
    public sProdustStatus: ProductStatusService,
    public sManufacturer: ManufacturerService,
    public authService:AuthService,
    private router: Router,
    private cartService: CartService
  ) {}
  ngOnInit(): void {
    this.sProducts.getAll().subscribe({
      next: succ => {
        this.allProducts = succ;
        this.loadCartItems(); 
      },
      error: err => console.log(err.message)
    });
  
    this.sCategory.getAll().subscribe({
      next: succ => this.allCategory = succ,
      error: err => console.log(err.message)
    });
    
    this.sManufacturer.getAll().subscribe(m => this.allManufacturers = m);
    this.sProdustStatus.getAll().subscribe(s => this.allStatuses = s);
  }

  getFilteredProducts(): void {
    const { productStatusId, manufacturerId } = this.filterParams;

    this.sProducts.getByFilter(this.minValue, this.maxValue, productStatusId, manufacturerId).subscribe({
      next: products => this.allProducts = products,
      error: err => console.error(err)
    });
  }

  byCategory(id: number): void {
    this.sProducts.getByCategory(id).subscribe(products => {
      this.allProducts = products;
    });
  }

  sortProducts(): void {
    switch(this.sortBy) {
      case 'priceAsc':
        this.allProducts.sort((a, b) => a.price - b.price);
        break;
      case 'priceDesc':
        this.allProducts.sort((a, b) => b.price - a.price);
        break;
      case 'nameAsc':
        this.allProducts.sort((a, b) => a.name.localeCompare(b.name));
        break;
      case 'nameDesc':
        this.allProducts.sort((a, b) => b.name.localeCompare(a.name));
        break;
      default:
        break;
    }
  }
  openAddProductForm(): void{
    this.router.navigate(['/add-product']);
  }
  // הוספת מתודה שמחזירה true אם המוצר בסל
isInCart(productId: number): boolean {
  const cart = JSON.parse(localStorage.getItem('cart') || '[]') as Product[];
  return cart.some(p => p.id === productId);
}
cartProductIds: number[] = [];

loadCartItems(): void {
  const cartItems = this.cartService.getItems();
  this.cartProductIds = cartItems.map(item => item.productId);
}

}
