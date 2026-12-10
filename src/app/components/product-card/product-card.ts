
import { Component, Input, Output, EventEmitter, inject } from '@angular/core';
import { CartService } from '../../services/cart.service';

@Component({
  selector: 'app-product-card',
  standalone: true,
  templateUrl: './product-card.html',
  styleUrl: './product-card.css'
})
export class ProductCard {

  private cartService = inject(CartService);

  @Input() productId: number = 0;
  @Input() productName: string = 'Laptop';

  @Output() productSelected = new EventEmitter<string>();

  message: string = '';

  selectProduct(): void {
    this.productSelected.emit(this.productName);
  }

  addToCart(): void {
    if (this.productId <= 0) {
      this.message = 'Invalid product ID';
      return;
    }

    this.cartService.addToCart(this.productId, 1).subscribe({
      next: () => {
        this.message = 'Product added to cart successfully!';
      },
      error: (error) => {
        console.error('Add to cart failed:', error);
        this.message = 'Unable to add product to cart.';
      }
    });
  }
}
