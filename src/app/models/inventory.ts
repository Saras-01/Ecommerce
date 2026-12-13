export interface Inventory {
  productId: number;
  productName: string;
  categoryName: string | null;
  stockQuantity: number;
  isActive: boolean;
}