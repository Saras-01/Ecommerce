import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { vi } from 'vitest';
import { CategoryManagement } from './category-management';

describe('CategoryManagement', () => {
  let component: CategoryManagement;
  let fixture: ComponentFixture<CategoryManagement>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CategoryManagement],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(CategoryManagement);
    component = fixture.componentInstance;

    // Prevent automatic API calls during component initialization.
    vi.spyOn(component, 'loadCategories');

    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should display the Category Management heading', () => {
    expect(fixture.nativeElement.textContent)
      .toContain('Category Management');
  });

  it('should initialize an empty category list', () => {
    expect(component.categories).toEqual([]);
  });

  it('should initialize an empty category form', () => {
    expect(component.categoryForm.categoryName).toBe('');
    expect(component.categoryForm.description).toBe('');
  });

  it('should display Add Category button', () => {
    expect(fixture.nativeElement.textContent).toContain('Add Category');
  });
});