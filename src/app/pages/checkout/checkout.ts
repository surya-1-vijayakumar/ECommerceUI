
import {
  Component,
  OnInit,
  ChangeDetectorRef,
  inject
} from '@angular/core';

import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { Router } from '@angular/router';

import { OrderService } from '../../services/order.service';
import { CartService } from '../../services/cart.service';
import { PaymentService } from '../../services/payment.service';

import { CreateOrder } from '../../models/order.model';
import { CreatePayment } from '../../models/payment.model';
import { CartItem } from '../../models/cart';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './checkout.html'
})
export class Checkout implements OnInit {

  private fb = inject(FormBuilder);
  private orderService = inject(OrderService);
  private cartService = inject(CartService);
  private paymentService = inject(PaymentService);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);

  cart: CartItem[] = [];
  loading = false;
  isLoadingCart = false;
  errorMessage = '';
  successMessage = '';

  checkoutForm = this.fb.group({
    shippingAddress: ['', [
      Validators.required,
      Validators.minLength(10)
    ]],
    paymentMethod: ['UPI', Validators.required]
  });

  ngOnInit(): void {
    console.log('CHECKOUT COMPONENT INITIALIZED');
    this.loadCart();
  }

  // Load cart items
  loadCart(): void {
    console.log('CHECKOUT LOAD CART METHOD EXECUTED');

    this.isLoadingCart = true;
    this.errorMessage = '';
    this.cdr.detectChanges();

    console.log('Loading cart started');

    this.cartService.getCart().subscribe({
      next: (response) => {
        console.log('Cart API response:', response);
        console.log('Is array:', Array.isArray(response));

        this.cart = response;
        this.isLoadingCart = false;

        console.log('Cart loading completed:', this.cart);
        console.log('Total amount:', this.totalAmount);

        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Cart API error:', error);

        this.errorMessage = 'Unable to load cart.';
        this.isLoadingCart = false;

        this.cdr.detectChanges();
      },
      complete: () => {
        console.log('Cart request completed');
      }
    });
  }

  // Calculate total
  get totalAmount(): number {
    return this.cart.reduce(
      (total, item) => total + item.subTotal,
      0
    );
  }

  // Create order and process payment
  placeOrder(): void {
    if (this.checkoutForm.invalid || this.loading) {
      this.checkoutForm.markAllAsTouched();
      return;
    }

    if (this.cart.length === 0 || this.totalAmount <= 0) {
      this.errorMessage = 'Your cart is empty.';
      return;
    }

    const order: CreateOrder = {
      shippingAddress:
        this.checkoutForm.value.shippingAddress!.trim()
    };

    this.loading = true;
    this.errorMessage = '';
    this.successMessage = '';
    this.cdr.detectChanges();

    this.orderService.checkout(order).subscribe({
      next: (orderResponse) => {
        const payment: CreatePayment = {
          orderId: orderResponse.orderId,
          paymentMethod: this.checkoutForm.value.paymentMethod!
        };

        this.paymentService.processPayment(payment).subscribe({
          next: (paymentResponse) => {
            this.loading = false;

            if (paymentResponse.paymentStatus === 'Success') {
              this.successMessage = 'Payment successful!';
              this.cdr.detectChanges();

              this.router.navigate([
                '/order-confirmation',
                orderResponse.orderId
              ]);
            } else {
              this.errorMessage =
                `Order #${orderResponse.orderId} was created, but payment was not successful.`;

              this.cdr.detectChanges();
            }
          },
          error: (error) => {
            this.loading = false;
            this.errorMessage =
              `Order #${orderResponse.orderId} was created, but payment processing failed. ` +
              (error.error?.message ?? 'Please check My Orders.');

            this.cdr.detectChanges();
          }
        });
      },
      error: (error) => {
        this.loading = false;
        this.errorMessage =
          error.error?.message ?? 'Order placement failed.';

        this.cdr.detectChanges();
      }
    });
  }
}
