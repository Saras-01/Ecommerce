import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ProductCard } from '../product-card/product-card';
import { ProductService } from '../../services/product';
import { CartService } from '../../services/cart';
import { Product } from '../../models/product';

@Component({
  selector: 'app-home',
  imports: [FormsModule, ProductCard],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit {

  title = 'Welcome to ShopEase!';
  description = 'Discover amazing products at affordable prices.';
  imageUrl = '/assets/product.jpg';

  searchText = '';
  products: Product[] = [];
  errorMessage = '';
  successMessage = '';

  constructor(
    private productService: ProductService,
    private cartService: CartService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.productService.getProducts().subscribe({
      next: (data: Product[]) => {
        this.products = data.filter(product => product.isActive);
        this.errorMessage = '';
      },
      error: (error) => {
        console.error('Error fetching products:', error);
        this.errorMessage = 'Unable to load products.';
      }
    });
  }

  shopNow(): void {
    this.router.navigate(['/products']);
  }

  handleAddToCart(product: Product): void {
    const added = this.cartService.addToCart(product);

    if (added) {
      this.successMessage = `${product.productName} added to cart!`;
    } else {
      this.successMessage =
        `Unable to add ${product.productName}. Stock limit reached.`;
    }

    setTimeout(() => {
      this.successMessage = '';
    }, 3000);
  }

  get filteredProducts(): Product[] {
    return this.products.filter(product =>
      product.productName
        .toLowerCase()
        .includes(this.searchText.toLowerCase())
    );
  }

  get cartCount(): number {
    return this.cartService.getCartCount();
  }
}