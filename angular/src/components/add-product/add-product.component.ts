import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ProductsService } from '../../services/products.service';
import { CategoryService } from '../../services/category.service';
import { ManufacturerService } from '../../services/manufacturer.service';
import { ProductStatusService } from '../../services/product-status.service';
import { Category } from '../../classes/Category';
import { Manufacturer } from '../../classes/Manufacturer';
import { ProductStatus } from '../../classes/ProductStatus';
import { Product } from '../../classes/Product';
import { Router } from '@angular/router';

@Component({
  selector: 'app-add-product',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './add-product.component.html',
  styleUrls: ['./add-product.component.css']
})
export class AddProductComponent implements OnInit {
  form: FormGroup;
  allCategories: Category[] = [];
  allManufacturers: Manufacturer[] = [];
  allStatuses: ProductStatus[] = [];
  submitted = false;
  successMessage = '';
  errorMessage = '';
  selectedImage: File | null = null;

  constructor(
    private fb: FormBuilder,
    private productsService: ProductsService,
    private categoryService: CategoryService,
    private manufacturerService: ManufacturerService,
    private statusService: ProductStatusService,
    private router: Router
  ) {
    this.form = this.fb.group({
      id: [0],
      name: ['', Validators.required],
      price: [null, [Validators.required, Validators.min(1)]],
      Description: [''],
      categoryId: [null, Validators.required],
      manufacturerId: [null, Validators.required],
      productStatusId: [null, Validators.required],
      imagePath: ['']
    });
  }

  ngOnInit(): void {
    this.categoryService.getAll().subscribe(categories => this.allCategories = categories);
    this.manufacturerService.getAll().subscribe(manufacturers => this.allManufacturers = manufacturers);
    this.statusService.getAll().subscribe(statuses => this.allStatuses = statuses);
  }

  get f() {
    return this.form.controls;
  }

  onSubmit(): void {
    this.submitted = true;
    this.successMessage = '';
    this.errorMessage = '';
  
    if (this.form.invalid) return;
  
    const product = this.form.value as Product;
  
    this.productsService.addProductWithImage(product, this.selectedImage).subscribe({
      next: () => {
        alert("המוצר נוסף !");
        this.successMessage = 'המוצר נוסף בהצלחה!';
        this.form.reset();
        this.selectedImage = null;
        this.submitted = false;
      },
      error: (err) => {
        this.errorMessage = 'אירעה שגיאה: ' + err.message;
      }
    });
  }
  
  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.selectedImage = input.files[0];
    }
  }
  
}
