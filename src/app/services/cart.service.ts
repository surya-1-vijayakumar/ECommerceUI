
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CartItem } from '../models/cart';

@Injectable({
  providedIn: 'root'
})
export class CartService {

  private http = inject(HttpClient);

  private apiUrl = 'http://localhost:5009/api/Cart';

  // GET: Get logged-in user's cart
  getCart(): Observable<CartItem[]> {
    return this.http.get<CartItem[]>(this.apiUrl);
  }

  // POST: Add product to cart
  addToCart(productId: number, quantity: number = 1): Observable<void> {
    return this.http.post<void>(this.apiUrl, {
      productId,
      quantity
    });
  }

  // PUT: Update cart item quantity
  updateCartItem(cartItemId: number, quantity: number): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/items/${cartItemId}`,
      { quantity }
    );
  }

  // DELETE: Remove one cart item
  removeCartItem(cartItemId: number): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/items/${cartItemId}`
    );
  }

  // DELETE: Clear entire cart
  clearCart(): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/clear`);
  }
}
