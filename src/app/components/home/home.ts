
import {
  Component,
  OnInit,
  OnDestroy,
  inject
} from '@angular/core';

import { Product } from '../../models/product';
import { ProductService } from '../../services/product.service';

@Component({
  selector: 'app-home',
  standalone: true,
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home implements OnInit, OnDestroy {

  private productService = inject(ProductService);

  title = 'Welcome to E-Commerce';
  message = 'Shop your favourite products!';

  products: Product[] = [];
  errorMessage = '';
  isLoading = false;

  ngOnInit(): void {
    console.log('Home component initialized');
    this.loadProducts();
  }

  loadProducts(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.productService.getProducts().subscribe({
      next: (data: Product[]) => {

        console.log('Products received:', data);
        console.log('Product count:', data.length);

        this.products = data;
        this.isLoading = false;
      },

      error: (error) => {
        console.error('API Error:', error);

        this.errorMessage = 'Unable to load products.';
        this.isLoading = false;
      }
    });
  }

  changeMessage(): void {
    this.message = 'Thank you for visiting!';
  }

  ngOnDestroy(): void {
    console.log('Home component destroyed');
  }
}
