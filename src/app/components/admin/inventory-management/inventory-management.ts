import {
  Component,
  OnInit,
  signal,
  computed,
  effect,
  inject
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { InventoryService } from '../../../services/inventory';

import { Inventory } from '../../../models/inventory';
import { StockAlert } from '../../../models/stock-alert';

@Component({
  selector: 'app-inventory-management',
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './inventory-management.html',
  styleUrl: './inventory-management.css'
})
export class InventoryManagement implements OnInit {

  private inventoryService = inject(InventoryService);

  // ==============================
  // SIGNALS
  // ==============================

  inventory = signal<Inventory[]>([]);

  lowStockProducts = signal<StockAlert[]>([]);

  outOfStockProducts = signal<StockAlert[]>([]);

  loading = signal<boolean>(false);

  errorMessage = signal<string>('');

  successMessage = signal<string>('');

  // ==============================
  // COMPUTED SIGNALS
  // ==============================

  totalProducts = computed(
    () => this.inventory().length
  );

  totalStock = computed(() =>
    this.inventory().reduce(
      (total, item) => total + item.stockQuantity,
      0
    )
  );

  lowStockCount = computed(
    () => this.lowStockProducts().length
  );

  outOfStockCount = computed(
    () => this.outOfStockProducts().length
  );

  // ==============================
  // FORM DATA
  // ==============================

  selectedProductId: number | null = null;

  adjustmentQuantity: number | null = null;

  // ==============================
  // CONSTRUCTOR - EFFECT
  // ==============================

  constructor() {

    effect(() => {

      console.log(
        'Inventory state updated:',
        this.inventory().length
      );

    });

  }

  // ==============================
  // INITIALIZATION
  // ==============================

  ngOnInit(): void {

    this.loadInventory();

    this.loadLowStock();

    this.loadOutOfStock();

  }

  // ==============================
  // LOAD INVENTORY
  // ==============================

  loadInventory(): void {

    this.loading.set(true);

    this.errorMessage.set('');

    this.inventoryService.getAllInventory().subscribe({

      next: (response) => {

        this.inventory.set(response);

        this.loading.set(false);

      },

      error: (error) => {

        console.error('Inventory loading failed:', error);

        this.errorMessage.set(
          'Unable to load inventory.'
        );

        this.loading.set(false);

      }

    });

  }

  // ==============================
  // LOAD LOW STOCK
  // ==============================

  loadLowStock(): void {

    this.inventoryService.getLowStockProducts().subscribe({

      next: (response) => {

        this.lowStockProducts.set(response);

      },

      error: (error) => {

        console.error(error);

      }

    });

  }

  // ==============================
  // LOAD OUT OF STOCK
  // ==============================

  loadOutOfStock(): void {

    this.inventoryService.getOutOfStockProducts().subscribe({

      next: (response) => {

        this.outOfStockProducts.set(response);

      },

      error: (error) => {

        console.error(error);

      }

    });

  }

  // ==============================
  // ADJUST STOCK
  // ==============================

  adjustStock(): void {

    this.errorMessage.set('');

    this.successMessage.set('');

    if (
      this.selectedProductId === null ||
      this.adjustmentQuantity === null ||
      this.adjustmentQuantity === 0
    ) {

      this.errorMessage.set(
        'Please select a product and enter a valid adjustment quantity.'
      );

      return;

    }

    this.inventoryService.adjustStock(
      this.selectedProductId,
      this.adjustmentQuantity
    ).subscribe({

      next: () => {

        this.successMessage.set(
          'Stock adjusted successfully.'
        );

        this.adjustmentQuantity = null;

        this.selectedProductId = null;

        this.refreshInventory();

      },

      error: (error) => {

        this.errorMessage.set(
          error.error?.message || 'Unable to adjust stock.'
        );

      }

    });

  }

  // ==============================
  // REFRESH INVENTORY
  // ==============================

  refreshInventory(): void {

    this.loadInventory();

    this.loadLowStock();

    this.loadOutOfStock();

  }

}