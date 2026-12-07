import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { ProductService } from '../../../services/product';
import { CategoryService } from '../../../services/category';

import { Product } from '../../../models/product';
import { Category } from '../../../models/category';

@Component({
  selector: 'app-product-management',
  imports: [FormsModule],
  templateUrl: './product-management.html',
  styleUrl: './product-management.css'
})
export class ProductManagement implements OnInit {

  products: Product[] = [];
  categories: Category[] = [];

  editingProductId: number | null = null;

  productForm = {
    productName: '',
    description: '',
    price: 0,
    stockQuantity: 0,
    categoryId: 0
  };

  errorMessage = '';
  successMessage = '';

  constructor(
    private productService: ProductService,
    private categoryService: CategoryService
  ) {}

  ngOnInit(): void {
    this.loadProducts();
    this.loadCategories();
  }

  // GET: Load all products
  loadProducts(): void {
    this.productService.getProducts().subscribe({
      next: (data: Product[]) => {
        this.products = data;
      },
      error: (error: any) => {
        console.error(error);
        this.errorMessage = 'Unable to load products.';
      }
    });
  }

  // GET: Load all categories
  loadCategories(): void {
    this.categoryService.getCategories().subscribe({
      next: (data: Category[]) => {
        this.categories = data;
      },
      error: (error: any) => {
        console.error(error);
        this.errorMessage = 'Unable to load categories.';
      }
    });
  }

  // POST: Add a new product
  addProduct(): void {

    this.productService.addProduct(this.productForm).subscribe({
      next: () => {
        this.successMessage = 'Product added successfully!';
        this.errorMessage = '';

        this.resetForm();
        this.loadProducts();
      },
      error: (error: any) => {
        console.error(error);
        this.errorMessage = 'Unable to add product.';
        this.successMessage = '';
      }
    });
  }

  // Load selected product into the form
  editProduct(product: Product): void {

    this.editingProductId = product.productId;

    this.productForm = {
      productName: product.productName,
      description: product.description ?? '',
      price: product.price,
      stockQuantity: product.stockQuantity,
      categoryId: product.categoryId
    };

    this.successMessage = '';
    this.errorMessage = '';
  }

  // PUT: Update existing product
  updateProduct(): void {

    if (this.editingProductId === null) {
      return;
    }

    const product = this.products.find(
      p => p.productId === this.editingProductId
    );

    if (!product) {
      return;
    }

    const updatedData = {
      ...this.productForm,
      isActive: product.isActive
    };

    this.productService.updateProduct(
      this.editingProductId,
      updatedData
    ).subscribe({
      next: () => {
        this.successMessage = 'Product updated successfully!';
        this.errorMessage = '';

        this.editingProductId = null;
        this.resetForm();
        this.loadProducts();
      },
      error: (error: any) => {
        console.error(error);
        this.errorMessage = 'Unable to update product.';
        this.successMessage = '';
      }
    });
  }

  // DELETE: Delete a product
  deleteProduct(id: number): void {

    const confirmed = confirm(
      'Are you sure you want to delete this product?'
    );

    if (!confirmed) {
      return;
    }

    this.productService.deleteProduct(id).subscribe({
      next: () => {
        this.successMessage = 'Product deleted successfully!';
        this.errorMessage = '';

        this.loadProducts();
      },
      error: (error: any) => {
        console.error(error);
        this.errorMessage = 'Unable to delete product.';
        this.successMessage = '';
      }
    });
  }

  // Clear the form
  resetForm(): void {

    this.productForm = {
      productName: '',
      description: '',
      price: 0,
      stockQuantity: 0,
      categoryId: 0
    };
  }

  // Cancel editing
  cancelEdit(): void {

    this.editingProductId = null;
    this.resetForm();

    this.successMessage = '';
    this.errorMessage = '';
  }
}