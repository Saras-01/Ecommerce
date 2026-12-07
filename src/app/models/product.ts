export interface Product {
  productId: number;
  productName: string;
  description: string | null;
  price: number;
  stockQuantity: number;
  isActive: boolean;
  categoryId: number;
  categoryName: string | null;
}