import { Component } from '@angular/core';
import { ProductCard } from '../product-card/product-card';

@Component({
  selector: 'app-products',
  imports: [ProductCard],
  templateUrl: './products.html',
  styleUrl: './products.css',
})
export class Products {

  // Initial product data
  products = [
    {
      id: 1,
      name: 'Samsung Galaxy S24',
      price: 45000
    },
    {
      id: 2,
      name: 'Apple iPhone 15',
      price: 65000
    },
    {
      id: 3,
      name: 'Wireless Headphones',
      price: 2500
    }
  ];

  // Add to Cart event
  handleAddToCart(product: string): void {
    console.log(product + ' added to cart');
  }
}