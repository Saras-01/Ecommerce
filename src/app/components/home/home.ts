import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-home',
  imports: [FormsModule],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit, OnDestroy {

  title = 'Welcome to Ecommerce!';
  description = 'Discover amazing products at affordable prices.';
  buttonDisabled = false;
  imageUrl = '/assets/product.jpg';
  searchText = '';

  ngOnInit(): void {
    console.log('Home component initialized successfully!');
  }
  ngOnDestroy(): void {
  console.log('Home component destroyed!');
}

  shopNow(): void {
    alert('Welcome to our Ecommerce Store!');
  }
}