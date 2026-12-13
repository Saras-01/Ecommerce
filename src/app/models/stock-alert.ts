export interface StockAlert {
  productId: number;
  productName: string;
  categoryName: string | null;
  stockQuantity: number;
}