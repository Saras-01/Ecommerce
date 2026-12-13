import { ApplicationConfig } from '@angular/core';

import { provideRouter } from '@angular/router';

import {
  provideHttpClient,
  withInterceptorsFromDi,
  HTTP_INTERCEPTORS
} from '@angular/common/http';

import { AuthInterceptor } from './interceptors/auth-interceptor';

import { routes } from './app.routes';

// NgRx imports
import { provideStore } from '@ngrx/store';
import { provideEffects } from '@ngrx/effects';
import { provideStoreDevtools } from '@ngrx/store-devtools';

// Inventory NgRx imports
import { inventoryReducer } from './store/inventory/inventory.reducer';
import { InventoryEffects } from './store/inventory/inventory.effects';

export const appConfig: ApplicationConfig = {
  providers: [

    // Angular Routing
    provideRouter(routes),

    // HTTP Client
    provideHttpClient(withInterceptorsFromDi()),

    // Authentication Interceptor
    {
      provide: HTTP_INTERCEPTORS,
      useClass: AuthInterceptor,
      multi: true
    },

    // NgRx Store
    provideStore({
      inventory: inventoryReducer
    }),

    // NgRx Effects
    provideEffects(InventoryEffects),

    // NgRx DevTools
    provideStoreDevtools({
      maxAge: 25,
      logOnly: false
    })

  ]
};