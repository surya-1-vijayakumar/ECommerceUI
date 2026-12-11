
import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { OrderService } from './order.service';
import { Order, CreateOrder } from '../models/order.model';

describe('OrderService', () => {
  let service: OrderService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5009/api/Orders';

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        OrderService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(OrderService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should create an order successfully', () => {
    const orderData: CreateOrder = {
      shippingAddress: 'Madurai, Tamil Nadu'
    };

    const mockOrder = {
      orderId: 1,
      totalAmount: 3500,
      status: 'Pending'
    } as Order;

    service.checkout(orderData).subscribe(response => {
      expect(response.orderId).toBe(1);
      expect(response.totalAmount).toBe(3500);
    });

    const request = httpMock.expectOne(`${apiUrl}/checkout`);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(orderData);

    request.flush(mockOrder, { status: 201, statusText: 'Created' });
  });

  it('should handle checkout API errors', () => {
    const orderData: CreateOrder = {
      shippingAddress: 'Madurai, Tamil Nadu'
    };

    service.checkout(orderData).subscribe({
      next: () => {
        throw new Error('Expected checkout request to fail');
      },
      error: error => {
        expect(error.status).toBe(400);
      }
    });

    const request = httpMock.expectOne(`${apiUrl}/checkout`);

    request.flush(
      { message: 'Order placement failed' },
      { status: 400, statusText: 'Bad Request' }
    );
  });

  it('should retrieve customer order history', () => {
    const mockOrders = [
      {
        orderId: 1,
        totalAmount: 3500,
        status: 'Confirmed'
      },
      {
        orderId: 2,
        totalAmount: 1500,
        status: 'Pending'
      }
    ] as Order[];

    service.getOrders().subscribe(response => {
      expect(response.length).toBe(2);
      expect(response[0].orderId).toBe(1);
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('GET');

    request.flush(mockOrders);
  });

  it('should retrieve order details by ID', () => {
    const mockOrder = {
      orderId: 3,
      totalAmount: 3500,
      status: 'Confirmed'
    } as Order;

    service.getOrderById(3).subscribe(response => {
      expect(response.orderId).toBe(3);
      expect(response.status).toBe('Confirmed');
    });

    const request = httpMock.expectOne(`${apiUrl}/3`);

    expect(request.request.method).toBe('GET');

    request.flush(mockOrder);
  });

  it('should cancel an order successfully', () => {
    const mockOrder = {
      orderId: 3,
      status: 'Cancelled'
    } as Order;

    service.cancelOrder(3).subscribe(response => {
      expect(response.orderId).toBe(3);
      expect(response.status).toBe('Cancelled');
    });

    const request = httpMock.expectOne(`${apiUrl}/3/cancel`);

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({});

    request.flush(mockOrder);
  });
});
