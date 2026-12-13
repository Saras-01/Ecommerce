import { createAction, props } from '@ngrx/store';
import { Inventory } from '../../models/inventory';

// Load Inventory
export const loadInventory = createAction(
  '[Inventory] Load Inventory'
);

// Load Inventory Success
export const loadInventorySuccess = createAction(
  '[Inventory] Load Inventory Success',
  props<{ inventory: Inventory[] }>()
);

// Load Inventory Failure
export const loadInventoryFailure = createAction(
  '[Inventory] Load Inventory Failure',
  props<{ error: string }>()
);

// Adjust Stock
export const adjustStock = createAction(
  '[Inventory] Adjust Stock',
  props<{
    productId: number;
    adjustmentQuantity: number;
  }>()
);

// Adjust Stock Success
export const adjustStockSuccess = createAction(
  '[Inventory] Adjust Stock Success'
);

// Adjust Stock Failure
export const adjustStockFailure = createAction(
  '[Inventory] Adjust Stock Failure',
  props<{ error: string }>()
);