
export interface CreatePayment {
  orderId: number;
  paymentMethod: string;
}

export interface Payment {
  paymentId: number;
  orderId: number;
  amount: number;
  paymentMethod: string;
  paymentStatus: string;
}
