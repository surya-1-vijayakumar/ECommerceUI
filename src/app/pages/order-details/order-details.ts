
import {
  Component,
  OnInit,
  ChangeDetectorRef,
  inject
} from '@angular/core';

import { CommonModule, DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { OrderService } from '../../services/order.service';
import { Order } from '../../models/order.model';

@Component({
  selector: 'app-order-details',
  standalone: true,
  imports: [CommonModule, DatePipe, RouterLink],
  templateUrl: './order-details.html',
  styleUrl: './order-details.css'
})
export class OrderDetails implements OnInit {

  private route = inject(ActivatedRoute);
  private orderService = inject(OrderService);
  private cdr = inject(ChangeDetectorRef);

  order?: Order;
  isLoading = false;
  isCancelling = false;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    const orderId = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(orderId) || orderId <= 0) {
      this.errorMessage = 'Invalid order ID.';
      return;
    }

    this.loadOrder(orderId);
  }

  loadOrder(orderId: number): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.orderService.getOrderById(orderId).subscribe({
      next: (response) => {
        this.order = response;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Load Order Details Error:', error);
        this.errorMessage =
          error.error?.message ?? 'Unable to load order details.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  cancelOrder(): void {
    if (!this.order || this.isCancelling) {
      return;
    }

    if (!confirm('Are you sure you want to cancel this order?')) {
      return;
    }

    this.isCancelling = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.orderService.cancelOrder(this.order.orderId).subscribe({
      next: (response) => {
        this.order = response;
        this.isCancelling = false;
        this.successMessage = 'Order cancelled successfully!';
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Cancel Order Error:', error);
        this.isCancelling = false;
        this.errorMessage =
          error.error?.message ?? 'Unable to cancel this order.';
        this.cdr.detectChanges();
      }
    });
  }
}
