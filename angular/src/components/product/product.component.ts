import { Component, Input } from '@angular/core';
import { Product } from '../../classes/Product';
import { RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  standalone: true,
  selector: 'app-product',
  imports: [RouterModule, CommonModule],
  templateUrl: './product.component.html',
  styleUrl: './product.component.css'
})
export class ProductComponent {
  @Input()product!:Product
  @Input() isInCart: boolean = false;
  
}
