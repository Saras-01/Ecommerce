import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { Products } from './products';
import { Product } from '../../models/product';

describe('Products', () => {
  let component: Products;
  let fixture: ComponentFixture<Products>;
  let httpMock: HttpTestingController;

  const apiUrl = 'https://localhost:7099/api/product';

  const mockProduct: Product = {
    productId: 1,
    productName: 'Laptop',
    description: 'Gaming Laptop',
    price: 50000,
    stockQuantity: 10,
    isActive: true,
    categoryId: 1,
    categoryName: 'Electronics'
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Products],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);

    fixture = TestBed.createComponent(Products);
    component = fixture.componentInstance;
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should initialize an empty product list', () => {
    expect(component.products).toEqual([]);
  });

  it('should initialize an empty error message', () => {
    expect(component.errorMessage).toBe('');
  });

  it('should display Products heading', () => {
    fixture.detectChanges();

    const request = httpMock.expectOne(apiUrl);
    request.flush([]);

    fixture.detectChanges();

    expect(fixture.nativeElement.textContent)
      .toContain('Our Products');
  });

  it('should display no products message when list is empty', () => {
    fixture.detectChanges();

    const request = httpMock.expectOne(apiUrl);
    request.flush([]);

    fixture.detectChanges();

    expect(fixture.nativeElement.textContent)
      .toContain('No products available.');
  });

  it('should load products received from the API', () => {
  fixture.detectChanges();

  const request = httpMock.expectOne(apiUrl);

  expect(request.request.method).toBe('GET');

  request.flush([mockProduct]);

  expect(component.products.length).toBe(1);
  expect(component.products[0].productName).toBe('Laptop');
  expect(component.products[0].categoryName).toBe('Electronics');
  expect(component.products[0].price).toBe(50000);
});
});