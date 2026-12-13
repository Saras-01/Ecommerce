import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { InventoryService } from '../../../services/inventory';
import { Inventory } from '../../../models/inventory';
import { StockAlert } from '../../../models/stock-alert';

@Component({
  selector: 'app-inventory-management',
  imports: [CommonModule, FormsModule],
  templateUrl: './inventory-management.html',
  styleUrl: './inventory-management.css'
})
export class InventoryManagement implements OnInit {

  private inventoryService = inject(InventoryService);

  inventory = signal<Inventory[]>([]);
  lowStockProducts = signal<StockAlert[]>([]);
  outOfStockProducts = signal<StockAlert[]>([]);

  loading = signal<boolean>(false);
  errorMessage = signal<string>('');
  successMessage = signal<string>('');

  selectedProductId: number | null = null;
  adjustmentQuantity: number | null = null;

  ngOnInit(): void {
    this.loadInventory();
    this.loadLowStock();
    this.loadOutOfStock();
  }

  loadInventory(): void {
    this.loading.set(true);

    this.inventoryService.getAllInventory().subscribe({
      next: response => {
        this.inventory.set(response);
        this.loading.set(false);
      },
      error: () => {
        this.errorMessage.set('Unable to load inventory.');
        this.loading.set(false);
      }
    });
  }

  loadLowStock(): void {
    this.inventoryService.getLowStockProducts().subscribe({
      next: response => this.lowStockProducts.set(response),
      error: () => this.errorMessage.set('Unable to load low-stock products.')
    });
  }

  loadOutOfStock(): void {
    this.inventoryService.getOutOfStockProducts().subscribe({
      next: response => this.outOfStockProducts.set(response),
      error: () => this.errorMessage.set('Unable to load out-of-stock products.')
    });
  }

  adjustStock(): void {
    if (
      this.selectedProductId === null ||
      this.adjustmentQuantity === null ||
      this.adjustmentQuantity === 0
    ) {
      this.errorMessage.set('Enter a valid product and adjustment quantity.');
      return;
    }

    this.inventoryService.adjustStock(
      this.selectedProductId,
      this.adjustmentQuantity
    ).subscribe({
      next: () => {
        this.successMessage.set('Stock adjusted successfully.');

        this.adjustmentQuantity = null;

        this.loadInventory();
        this.loadLowStock();
        this.loadOutOfStock();
      },
      error: error => {
        this.errorMessage.set(
          error.error?.message || 'Unable to adjust stock.'
        );
      }
    });
  }
}