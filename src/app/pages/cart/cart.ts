
import {
  Component,
  OnInit,
  ChangeDetectorRef,
  inject
} from '@angular/core';

import { CartService } from '../../services/cart.service';
import { CartItem } from '../../models/cart';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [],
  templateUrl: './cart.html',
  styleUrl: './cart.css'
})
export class Cart implements OnInit {

  private cartService = inject(CartService);
  private cdr = inject(ChangeDetectorRef);

  cartItems: CartItem[] = [];
  isLoading = false;
  errorMessage = '';
  successMessage = '';

  get totalAmount(): number {
    return this.cartItems.reduce(
      (total, item) => total + item.subTotal,
      0
    );
  }

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.cartService.getCart().subscribe({
      next: (data) => {
        this.cartItems = data;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Load Cart Error:', error);
        this.errorMessage = 'Unable to load cart.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  increaseQuantity(item: CartItem): void {
    if (item.quantity >= 100) {
      this.errorMessage = 'Maximum quantity is 100.';
      return;
    }

    this.updateQuantity(item, item.quantity + 1);
  }

  decreaseQuantity(item: CartItem): void {
    if (item.quantity <= 1) {
      return;
    }

    this.updateQuantity(item, item.quantity - 1);
  }

  updateQuantity(item: CartItem, quantity: number): void {
    this.errorMessage = '';

    this.cartService.updateCartItem(
      item.cartItemId,
      quantity
    ).subscribe({
      next: () => {
        this.successMessage = 'Cart quantity updated!';
        this.loadCart();
      },
      error: (error) => {
        console.error('Update Cart Error:', error);
        this.errorMessage = 'Unable to update quantity.';
        this.cdr.detectChanges();
      }
    });
  }

  removeItem(cartItemId: number): void {
    if (!confirm('Remove this product from cart?')) {
      return;
    }

    this.cartService.removeCartItem(cartItemId).subscribe({
      next: () => {
        this.successMessage = 'Product removed from cart!';
        this.loadCart();
      },
      error: (error) => {
        console.error('Remove Cart Error:', error);
        this.errorMessage = 'Unable to remove product.';
        this.cdr.detectChanges();
      }
    });
  }

  clearCart(): void {
    if (!confirm('Are you sure you want to clear your cart?')) {
      return;
    }

    this.cartService.clearCart().subscribe({
      next: () => {
        this.successMessage = 'Cart cleared successfully!';
        this.loadCart();
      },
      error: (error) => {
        console.error('Clear Cart Error:', error);
        this.errorMessage = 'Unable to clear cart.';
        this.cdr.detectChanges();
      }
    });
  }
}
