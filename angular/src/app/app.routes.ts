import { Routes } from '@angular/router';
import { ProductsComponent } from '../components/products/products.component';
import { ProductDetailsComponent } from '../components/product-details/product-details.component';
import { CartComponent } from '../components/cart/cart.component';
import { RegisterComponent } from '../components/register/register.component';
import { LoginComponent } from '../components/login/login.component';
import { AddProductComponent } from '../components/add-product/add-product.component';

export const routes: Routes = [
  { path: '', redirectTo: 'products', pathMatch: 'full' },
  { path: 'products', component: ProductsComponent },
  { path: 'product-details/:id', component: ProductDetailsComponent },
  { path: 'cart', component: CartComponent },
  { path: 'register',component:RegisterComponent},
  { path: 'login',component:LoginComponent},
  { path: 'add-product',component:AddProductComponent}


];
