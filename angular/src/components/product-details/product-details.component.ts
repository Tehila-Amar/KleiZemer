import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ProductsService } from '../../services/products.service';
import { Product } from '../../classes/Product';
import { CartService } from '../../services/cart.service';
import { CartItem } from '../../classes/CartItem';
import { Location } from '@angular/common';

@Component({
  standalone: true,
  selector: 'app-product-details',
  templateUrl: './product-details.component.html',
  styleUrls: ['./product-details.component.css']
})
export class ProductDetailsComponent implements OnInit {
  product: Product | undefined;

  constructor(
    private route: ActivatedRoute,
    private productService: ProductsService,
    private cartService: CartService,
    private location:Location

  ) {}


  ngOnInit(): void {    
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (id) {
      this.productService.getById(id).subscribe(
        res => this.product = res,
        err => console.error(err)
      );
    }
  }

  addToCart(): void {
    if (this.product) {
      const item: CartItem = {
        productId: this.product.id!,
        name: this.product.name ||'מוצר',
        price: this.product.price!,
        imagePath: String(this.product.imagePath ?? 'kkk'),
        quantity: 1
      };
      this.cartService.addItem(item);
      
      // alert('המוצר נוסף לסל');
      
    }
    }
  
    goBack(): void {
      this.location.back();
    }
}
