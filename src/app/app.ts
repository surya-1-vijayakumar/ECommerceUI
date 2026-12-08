
import { Component } from '@angular/core';
import { RouterOutlet, RouterLink } from '@angular/router';

import { Header } from './components/header/header';
import { Navbar } from './components/navbar/navbar';
import { ProductCard } from './components/product-card/product-card';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    Header,
    Navbar,
    RouterOutlet,
    RouterLink,
    ProductCard
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  product = 'Laptop';

  selectedProduct = '';

  onProductSelected(name: string): void {
    this.selectedProduct = name;
  }
}
