
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreatePayment, Payment } from '../models/payment.model';

@Injectable({
  providedIn: 'root'
})
export class PaymentService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5009/api/Payments';

  processPayment(payment: CreatePayment): Observable<Payment> {
    return this.http.post<Payment>(
      `${this.apiUrl}/process`,
      payment
    );
  }

  getPaymentByOrderId(orderId: number): Observable<Payment> {
    return this.http.get<Payment>(
      `${this.apiUrl}/order/${orderId}`
    );
  }
}
