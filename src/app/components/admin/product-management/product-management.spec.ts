import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { vi } from 'vitest';

import { ProductManagement } from './product-management';

describe('ProductManagement', () => {
  let component: ProductManagement;
  let fixture: ComponentFixture<ProductManagement>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductManagement],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductManagement);
    component = fixture.componentInstance;

    vi.spyOn(component, 'loadProducts');
    vi.spyOn(component, 'loadCategories');

    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should display Product Management heading', () => {
    expect(fixture.nativeElement.textContent)
      .toContain('Product Management');
  });

  it('should initialize an empty product list', () => {
    expect(component.products).toEqual([]);
  });

  it('should initialize an empty category list', () => {
    expect(component.categories).toEqual([]);
  });

  it('should initialize an empty product form', () => {
    expect(component.productForm.productName).toBe('');
    expect(component.productForm.price).toBe(0);
    expect(component.productForm.stockQuantity).toBe(0);
  });

  it('should display Add Product button', () => {
    expect(fixture.nativeElement.textContent).toContain('Add Product');
  });
});