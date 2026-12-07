import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProductCard } from './product-card';
import { Product } from '../../models/product';

describe('ProductCard', () => {
  let component: ProductCard;
  let fixture: ComponentFixture<ProductCard>;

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
      imports: [ProductCard]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductCard);
    component = fixture.componentInstance;

    component.product = mockProduct;

    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should display product name', () => {
    expect(fixture.nativeElement.textContent).toContain('Laptop');
  });

  it('should display product price', () => {
    expect(fixture.nativeElement.textContent).toContain('50000');
  });

  it('should display category name', () => {
    expect(fixture.nativeElement.textContent).toContain('Electronics');
  });

  it('should emit product when Add to Cart is clicked', () => {
    let emittedProduct: Product | undefined;

    component.addToCart.subscribe((product: Product) => {
      emittedProduct = product;
    });

    component.onAddToCart();

    expect(emittedProduct).toEqual(mockProduct);
  });
});