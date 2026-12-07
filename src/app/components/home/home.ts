import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ProductCard } from '../product-card/product-card';
import { ProductService } from '../../services/product';
import { Product } from '../../models/product';

@Component({
  selector: 'app-home',
  imports: [FormsModule, ProductCard],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit, OnDestroy {

  title = 'Welcome to Ecommerce!';
  description = 'Discover amazing products at affordable prices.';

  imageUrl = '/assets/product.jpg';

  searchText = '';
  products: Product[] = [];
  errorMessage = '';

  constructor(private productService: ProductService) {}

  ngOnInit(): void {
    console.log('Home component initialized successfully!');

    this.productService.getProducts().subscribe({
      next: (data: Product[]) => {
        this.products = data;
      },
      error: (error: any) => {
        console.error('Error fetching products:', error);
        this.errorMessage = 'Unable to load products.';
      }
    });
  }

  ngOnDestroy(): void {
    console.log('Home component destroyed!');
  }

  shopNow(): void {
    alert('Welcome to our Ecommerce Store!');
  }

  handleAddToCart(product: Product): void {
    alert(product.productName + ' added to cart successfully!');
  }

  get filteredProducts(): Product[] {
    return this.products.filter(product =>
      product.productName.toLowerCase().includes(this.searchText.toLowerCase())
    );
  }
}