
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateOrder, Order } from '../models/order.model';

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5009/api/Orders';

  // 1. Checkout
  checkout(order: CreateOrder): Observable<Order> {
    return this.http.post<Order>(`${this.apiUrl}/checkout`, order);
  }

  // 2. Get customer order history
  getOrders(): Observable<Order[]> {
    return this.http.get<Order[]>(this.apiUrl);
  }

  // 3. Get order details
  getOrderById(orderId: number): Observable<Order> {
    return this.http.get<Order>(`${this.apiUrl}/${orderId}`);
  }

  // 4. Cancel order
  cancelOrder(orderId: number): Observable<Order> {
    return this.http.put<Order>(
      `${this.apiUrl}/${orderId}/cancel`,
      {}
    );
  }
}
