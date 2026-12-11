
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';

import { Checkout } from './checkout';

describe('Checkout', () => {
  let component: Checkout;
  let fixture: ComponentFixture<Checkout>;
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Checkout],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);

    fixture = TestBed.createComponent(Checkout);
    component = fixture.componentInstance;

    fixture.detectChanges();

    // Mock Cart API response.
    const cartRequest = httpMock.expectOne(
      'http://localhost:5009/api/Cart'
    );

    cartRequest.flush([]);

    await fixture.whenStable();
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should reject an empty delivery address', () => {
    component.checkoutForm.controls.shippingAddress.setValue('');

    expect(
      component.checkoutForm.controls.shippingAddress.hasError('required')
    ).toBe(true);
  });

  it('should reject an address shorter than 10 characters', () => {
    component.checkoutForm.controls.shippingAddress.setValue('Madurai');

    expect(
      component.checkoutForm.controls.shippingAddress.hasError('minlength')
    ).toBe(true);
  });

  it('should accept a valid delivery address', () => {
    component.checkoutForm.controls.shippingAddress.setValue(
      'Madurai, Tamil Nadu'
    );

    expect(
      component.checkoutForm.controls.shippingAddress.valid
    ).toBe(true);
  });

  it('should calculate the order total correctly', () => {
    component.cart = [
      {
        cartItemId: 1,
        productId: 6,
        productName: 'Sony Headphones',
        price: 3500,
        quantity: 2,
        subTotal: 7000
      },
      {
        cartItemId: 2,
        productId: 7,
        productName: 'Admin Test Product',
        price: 1500,
        quantity: 1,
        subTotal: 1500
      }
    ];

    expect(component.totalAmount).toBe(8500);
  });

  it('should prevent order placement when cart is empty', () => {
    component.checkoutForm.controls.shippingAddress.setValue(
      'Madurai, Tamil Nadu'
    );

    component.cart = [];

    component.placeOrder();

    expect(component.errorMessage).toBe('Your cart is empty.');
    expect(component.loading).toBe(false);
  });
});
