import { CartItem } from './cart-item';

export interface CartResponse {
  cartId: number;
  cartItems: CartItem[];
  totalAmount: number;
}