import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { CategoryService } from './category';
import { Category } from '../models/category';

describe('CategoryService', () => {
  let service: CategoryService;
  let httpMock: HttpTestingController;

  const apiUrl = 'https://localhost:7099/api/category';

  const mockCategory: Category = {
    categoryId: 1,
    categoryName: 'Electronics',
    description: 'Electronic devices and accessories',
    isActive: true
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        CategoryService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(CategoryService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  // GET: Retrieve all categories
  it('should retrieve all categories', () => {
    service.getCategories().subscribe(categories => {
      expect(categories.length).toBe(1);
      expect(categories[0].categoryName).toBe('Electronics');
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('GET');

    request.flush([mockCategory]);
  });

  // GET: Retrieve category by ID
  it('should retrieve category by ID', () => {
    service.getCategoryById(1).subscribe(category => {
      expect(category.categoryId).toBe(1);
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('GET');

    request.flush(mockCategory);
  });

  // POST: Add category
  it('should add a category', () => {
    const newCategory = {
      categoryName: 'Electronics',
      description: 'Electronic devices and accessories'
    };

    service.addCategory(newCategory).subscribe(category => {
      expect(category.categoryName).toBe('Electronics');
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(newCategory);

    request.flush(mockCategory);
  });

  // PUT: Update category
  it('should update a category', () => {
    const updatedCategory = {
      categoryName: 'Home Appliances',
      description: 'Updated category description',
      isActive: true
    };

    service.updateCategory(1, updatedCategory).subscribe(category => {
      expect(category.categoryName).toBe('Home Appliances');
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(updatedCategory);

    request.flush({
      ...mockCategory,
      ...updatedCategory
    });
  });

  // DELETE: Delete category
  it('should delete a category', () => {
    service.deleteCategory(1).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('DELETE');

    request.flush(null);
  });
});