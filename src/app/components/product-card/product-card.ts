import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-product-card',
  imports: [],
  templateUrl: './product-card.html',
  styleUrl: './product-card.css',
})
export class ProductCard {

  @Input() productName: string = '';
  @Input() price: number = 0;

  @Output() addToCart = new EventEmitter<string>();

  onAddToCart(): void {
    this.addToCart.emit(this.productName);
  }
}