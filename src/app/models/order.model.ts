
export interface CreateOrder {
  shippingAddress: string;
}

export interface OrderItem {
  productId: number;
  productName: string;
  unitPrice: number;
  quantity: number;
  subTotal: number;
}

export interface Order {
  orderId: number;
  orderDate: string;
  totalAmount: number;
  status: string;
  shippingAddress: string;
  orderItems: OrderItem[];
}
