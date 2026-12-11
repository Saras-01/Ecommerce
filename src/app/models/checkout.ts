export interface CheckoutRequest {
  deliveryAddress: string;
  paymentMethod: string;
}

export interface CheckoutItem {
  productId: number;
  productName: string;
  quantity: number;
  unitPrice: number;
  subtotal: number;
}

export interface CheckoutResponse {
  orderId: number;
  userId: number;
  orderDate: string;
  totalAmount: number;
  orderStatus: string;
  deliveryAddress: string;
  paymentStatus: string;
  transactionId: string;
  items: CheckoutItem[];
}