import { Inventory } from '../../models/inventory';

export interface InventoryState {
  inventory: Inventory[];
  loading: boolean;
  error: string | null;
}

export const initialInventoryState: InventoryState = {
  inventory: [],
  loading: false,
  error: null
};