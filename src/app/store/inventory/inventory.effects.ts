import { Injectable, inject } from '@angular/core';

import {
  Actions,
  createEffect,
  ofType
} from '@ngrx/effects';

import { of } from 'rxjs';

import {
  catchError,
  map,
  switchMap,
  concatMap
} from 'rxjs/operators';

import { InventoryService } from '../../services/inventory';

import * as InventoryActions from './inventory.actions';

@Injectable()
export class InventoryEffects {

  private actions$ = inject(Actions);

  private inventoryService = inject(InventoryService);


  // ==================================
  // LOAD INVENTORY EFFECT
  // ==================================

  loadInventory$ = createEffect(() =>
    this.actions$.pipe(

      ofType(InventoryActions.loadInventory),

      switchMap(() =>
        this.inventoryService.getAllInventory().pipe(

          map(inventory =>
            InventoryActions.loadInventorySuccess({
              inventory
            })
          ),

          catchError(error =>
            of(
              InventoryActions.loadInventoryFailure({
                error: error.error?.message ||
                       'Failed to load inventory.'
              })
            )
          )

        )
      )

    )
  );


  // ==================================
  // ADJUST STOCK EFFECT
  // ==================================

  adjustStock$ = createEffect(() =>
    this.actions$.pipe(

      ofType(InventoryActions.adjustStock),

      concatMap(({ productId, adjustmentQuantity }) =>

        this.inventoryService.adjustStock(
          productId,
          adjustmentQuantity
        ).pipe(

          map(() =>
            InventoryActions.adjustStockSuccess()
          ),

          catchError(error =>
            of(
              InventoryActions.adjustStockFailure({
                error: error.error?.message ||
                       'Stock adjustment failed.'
              })
            )
          )

        )

      )

    )
  );


  // ==================================
  // REFRESH INVENTORY AFTER ADJUSTMENT
  // ==================================

  refreshInventory$ = createEffect(() =>
    this.actions$.pipe(

      ofType(InventoryActions.adjustStockSuccess),

      map(() => InventoryActions.loadInventory())

    )
  );

}