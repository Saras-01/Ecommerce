import { Component, OnInit } from '@angular/core';
import { ProductCard } from '../product-card/product-card';
import { ProductService } from '../../services/product';
import { CartService } from '../../services/cart';
import { Product } from '../../models/product';

@Component({
  selector: 'app-products',
  imports: [ProductCard],
  templateUrl: './products.html',
  styleUrl: './products.css',
})
export class Products implements OnInit {

  products: Product[] = [];
  errorMessage = '';
  successMessage = '';
  isLoading = false;

  constructor(
    private productService: ProductService,
    private cartService: CartService
  ) {}

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.productService.getProducts().subscribe({
      next: (data: Product[]) => {
        this.products = data.filter(product => product.isActive);
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error fetching products:', error);
        this.errorMessage = 'Unable to load products.';
        this.isLoading = false;
      }
    });
  }

  handleAddToCart(product: Product): void {
    const added = this.cartService.addToCart(product);

    if (added) {
      this.successMessage = `${product.productName} added to cart!`;
    } else {
      this.successMessage = `Unable to add ${product.productName}. Stock limit reached.`;
    }

    setTimeout(() => {
      this.successMessage = '';
    }, 3000);
  }
}