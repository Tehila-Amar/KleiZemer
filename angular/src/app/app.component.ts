import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ProductsComponent } from "../components/products/products.component";
import { NavComponent } from "../components/nav/nav.component";

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, ProductsComponent, NavComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css',
  standalone: true
})
export class AppComponent {
  title = 'angular';
}
