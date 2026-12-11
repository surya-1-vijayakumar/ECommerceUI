
import {
  Component,
  OnInit,
  ChangeDetectorRef,
  inject
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { OrderService } from '../../services/order.service';
import { PaymentService } from '../../services/payment.service';

import { Order } from '../../models/order.model';
import { Payment } from '../../models/payment.model';

@Component({
  selector: 'app-order-confirmation',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './order-confirmation.html'
})
export class OrderConfirmation implements OnInit {

  private route = inject(ActivatedRoute);
  private orderService = inject(OrderService);
  private paymentService = inject(PaymentService);
  private cdr = inject(ChangeDetectorRef);

  order?: Order;
  payment?: Payment;

  errorMessage = '';
  loading = true;

  ngOnInit(): void {
    console.log('ORDER CONFIRMATION INITIALIZED');

    const orderId = Number(
      this.route.snapshot.paramMap.get('id')
    );

    console.log('Order ID:', orderId);

    if (!Number.isInteger(orderId) || orderId <= 0) {
      this.errorMessage = 'Invalid order ID.';
      this.loading = false;
      this.cdr.detectChanges();
      return;
    }

    this.loadOrderDetails(orderId);
  }

  // Load order and payment details
  loadOrderDetails(orderId: number): void {

    this.loading = true;
    this.errorMessage = '';

    this.orderService.getOrderById(orderId).subscribe({

      next: (orderResponse) => {

        console.log('Order response:', orderResponse);

        this.order = orderResponse;

        this.paymentService.getPaymentByOrderId(orderId).subscribe({

          next: (paymentResponse) => {

            console.log('Payment response:', paymentResponse);

            this.payment = paymentResponse;
            this.loading = false;

            console.log('Confirmation loading completed');

            this.cdr.detectChanges();
          },

          error: (error) => {

            console.error('Payment details error:', error);

            this.loading = false;
            this.errorMessage =
              'Order loaded, but payment details could not be loaded.';

            this.cdr.detectChanges();
          }
        });
      },

      error: (error) => {

        console.error('Order details error:', error);

        this.loading = false;
        this.errorMessage =
          error.error?.message ?? 'Unable to load order details.';

        this.cdr.detectChanges();
      }
    });
  }
}
