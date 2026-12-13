import {
  Component,
  OnInit,
  signal,
  computed,
  inject,
  ChangeDetectionStrategy
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { Store } from '@ngrx/store';
import { toSignal } from '@angular/core/rxjs-interop';

import { InventoryService } from '../../../services/inventory';

import { Inventory } from '../../../models/inventory';
import { StockAlert } from '../../../models/stock-alert';

import { InventoryState } from '../../../store/inventory/inventory.state';

import * as InventoryActions from '../../../store/inventory/inventory.actions';

interface AppState {
  inventory: InventoryState;
}

@Component({
  selector: 'app-inventory-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './inventory-management.html',
  styleUrl: './inventory-management.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class InventoryManagement implements OnInit {

  private store = inject(Store<AppState>);

  private inventoryService = inject(InventoryService);

  // NgRx Store State

  inventory = toSignal(
    this.store.select(state => state.inventory.inventory),
    { initialValue: [] as Inventory[] }
  );

  loading = toSignal(
    this.store.select(state => state.inventory.loading),
    { initialValue: false }
  );

  errorMessage = toSignal(
    this.store.select(state => state.inventory.error),
    { initialValue: null as string | null }
  );

  // Computed Signals

  totalProducts = computed(
    () => this.inventory().length
  );

 totalStock = computed(() =>
  this.inventory().reduce(
    (total: number, item: Inventory) => total + item.stockQuantity,
    0
  )
);

  // Local Signals for Stock Alerts

  lowStockProducts = signal<StockAlert[]>([]);
  
  outOfStockProducts = signal<StockAlert[]>([]);
  lowStockCount = computed(() => this.lowStockProducts().length);

outOfStockCount = computed(() => this.outOfStockProducts().length);

  successMessage = signal<string>('');

  // Form Data

  selectedProductId: number | null = null;

  adjustmentQuantity: number | null = null;

  ngOnInit(): void {

    this.loadInventory();

    this.loadLowStock();

    this.loadOutOfStock();

  }

  // Load Inventory Through NgRx

  loadInventory(): void {

    this.store.dispatch(
      InventoryActions.loadInventory()
    );

  }

  // Load Low Stock Products

  loadLowStock(): void {

    this.inventoryService.getLowStockProducts().subscribe({

      next: response => {
        this.lowStockProducts.set(response);
      },

      error: error => {
        console.error('Low stock loading failed:', error);
      }

    });

  }

  // Load Out of Stock Products

  loadOutOfStock(): void {

    this.inventoryService.getOutOfStockProducts().subscribe({

      next: response => {
        this.outOfStockProducts.set(response);
      },

      error: error => {
        console.error('Out of stock loading failed:', error);
      }

    });

  }

  // Adjust Stock Through NgRx

  adjustStock(): void {

    this.successMessage.set('');

    if (
      this.selectedProductId === null ||
      this.adjustmentQuantity === null ||
      this.adjustmentQuantity === 0
    ) {
      return;
    }

    this.store.dispatch(
      InventoryActions.adjustStock({
        productId: this.selectedProductId,
        adjustmentQuantity: this.adjustmentQuantity
      })
    );

    this.selectedProductId = null;

    this.adjustmentQuantity = null;

  }

  // Refresh Inventory

  refreshInventory(): void {

    this.loadInventory();

    this.loadLowStock();

    this.loadOutOfStock();

  }

}