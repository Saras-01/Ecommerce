import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ProductCard } from '../product-card/product-card';

@Component({
  selector: 'app-home',
  imports: [FormsModule, ProductCard],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit, OnDestroy {

  // Home page details
  title = 'Welcome to Ecommerce!';
  description = 'Discover amazing products at affordable prices.';

  // Product image
  imageUrl = '/assets/product.jpg';

  // Search
  searchText = '';

  // Product details
  productName = 'Samsung Galaxy S24';
  price = 45000;

  // Component initialization
  ngOnInit(): void {
    console.log('Home component initialized successfully!');
  }

  // Component destruction
  ngOnDestroy(): void {
    console.log('Home component destroyed!');
  }

  // Button click
  shopNow(): void {
    alert('Welcome to our Ecommerce Store!');
  }

  // Child-to-Parent communication
  handleAddToCart(product: string): void {
    alert(product + ' added to cart successfully!');
  }
}