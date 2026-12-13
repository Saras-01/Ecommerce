import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Inventory } from '../models/inventory';
import { StockAlert } from '../models/stock-alert';

@Injectable({
  providedIn: 'root'
})
export class InventoryService {

  private apiUrl = 'https://localhost:7099/api/Inventory';

  constructor(private http: HttpClient) {}

  getAllInventory(): Observable<Inventory[]> {
    return this.http.get<Inventory[]>(this.apiUrl);
  }

  getInventoryById(id: number): Observable<Inventory> {
    return this.http.get<Inventory>(`${this.apiUrl}/${id}`);
  }

  updateStock(
    id: number,
    stockQuantity: number
  ): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}/stock`, {
      stockQuantity
    });
  }

  adjustStock(
    id: number,
    adjustmentQuantity: number
  ): Observable<any> {
    return this.http.post(
      `${this.apiUrl}/${id}/adjust-stock`,
      { adjustmentQuantity }
    );
  }

  getLowStockProducts(): Observable<StockAlert[]> {
    return this.http.get<StockAlert[]>(
      `${this.apiUrl}/low-stock`
    );
  }

  getOutOfStockProducts(): Observable<StockAlert[]> {
    return this.http.get<StockAlert[]>(
      `${this.apiUrl}/out-of-stock`
    );
  }
}