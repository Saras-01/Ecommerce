
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { ProductCard } from '../product-card/product-card';
import { ProductService } from '../../services/product';
import { CartService } from '../../services/cart';
import { Product } from '../../models/product';

@Component({
  selector: 'app-products',
  imports: [ProductCard, FormsModule],
  templateUrl: './products.html',
  styleUrl: './products.css',
})
export class Products implements OnInit {

  products: Product[] = [];

  searchText = '';

  errorMessage = '';
  successMessage = '';
  isLoading = false;

  constructor(
    private productService: ProductService,
    private cartService: CartService
  ) {}

  ngOnInit(): void {
    this.isLoading = true;
    this.loadProducts();
  }

  // Fetch products from the backend API
  loadProducts(): void {
    this.productService.getProducts().subscribe({
      next: (data: Product[]) => {
        this.products = data.filter(product => product.isActive);

        this.isLoading = false;
        this.errorMessage = '';
      },

      error: (error) => {
        console.error('Error fetching products:', error);

        this.errorMessage = 'Unable to load products.';
        this.isLoading = false;
      }
    });
  }

  // Add product to cart
  handleAddToCart(product: Product): void {
    this.successMessage = '';
    this.errorMessage = '';

    this.cartService.addToCart(product.productId, 1).subscribe({
      next: () => {
        this.successMessage =
          `${product.productName} added to cart!`;

        setTimeout(() => {
          this.successMessage = '';
        }, 3000);
      },

      error: (error) => {
        console.error('Error adding product to cart:', error);

        this.errorMessage =
          error.error?.message || 'Unable to add product to cart.';
      }
    });
  }

  // Filter products based on search text
  get filteredProducts(): Product[] {
    return this.products.filter(product =>
      product.productName
        .toLowerCase()
        .includes(this.searchText.toLowerCase())
    );
  }

}