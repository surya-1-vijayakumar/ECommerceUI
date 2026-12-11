
import {
  Component,
  OnInit,
  ChangeDetectorRef,
  inject
} from '@angular/core';

import { CommonModule, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { OrderService } from '../../services/order.service';
import { Order } from '../../models/order.model';

@Component({
  selector: 'app-order-history',
  standalone: true,
  imports: [CommonModule, DatePipe, RouterLink],
  templateUrl: './order-history.html'
})
export class OrderHistory implements OnInit {

  private orderService = inject(OrderService);
  private cdr = inject(ChangeDetectorRef);

  orders: Order[] = [];
  isLoading = false;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.cdr.detectChanges();

    this.orderService.getOrders().subscribe({
      next: (response) => {
        console.log('Order history response:', response);

        this.orders = response;
        this.isLoading = false;

        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Order history error:', error);

        this.errorMessage = 'Unable to load order history.';
        this.isLoading = false;

        this.cdr.detectChanges();
      }
    });
  }

  cancelOrder(orderId: number): void {
    if (!confirm('Are you sure you want to cancel this order?')) {
      return;
    }

    this.orderService.cancelOrder(orderId).subscribe({
      next: () => {
        this.successMessage = 'Order cancelled successfully!';
        this.loadOrders();
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Cancel order error:', error);

        this.errorMessage =
          error.error?.message ?? 'Unable to cancel this order.';

        this.cdr.detectChanges();
      }
    });
  }
}
