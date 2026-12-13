import { createReducer, on } from '@ngrx/store';

import {
  loadInventory,
  loadInventorySuccess,
  loadInventoryFailure,
  adjustStock,
  adjustStockSuccess,
  adjustStockFailure
} from './inventory.actions';

import { initialInventoryState } from './inventory.state';

export const inventoryReducer = createReducer(

  initialInventoryState,

  // Load Inventory
  on(loadInventory, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  // Load Inventory Success
  on(loadInventorySuccess, (state, { inventory }) => ({
    ...state,
    inventory,
    loading: false,
    error: null
  })),

  // Load Inventory Failure
  on(loadInventoryFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Adjust Stock
  on(adjustStock, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  // Adjust Stock Success
  on(adjustStockSuccess, (state) => ({
    ...state,
    loading: false,
    error: null
  })),

  // Adjust Stock Failure
  on(adjustStockFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  }))

);