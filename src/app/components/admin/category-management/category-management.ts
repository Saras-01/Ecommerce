import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { CategoryService } from '../../../services/category';
import { Category } from '../../../models/category';

@Component({
  selector: 'app-category-management',
  imports: [FormsModule],
  templateUrl: './category-management.html',
  styleUrl: './category-management.css'
})
export class CategoryManagement implements OnInit {

  categories: Category[] = [];

  editingCategoryId: number | null = null;

  categoryForm = {
    categoryName: '',
    description: ''
  };

  errorMessage = '';
  successMessage = '';

  constructor(private categoryService: CategoryService) {}

  ngOnInit(): void {
    this.loadCategories();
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

  // POST: Add category
  addCategory(): void {
    this.categoryService.addCategory(this.categoryForm).subscribe({
      next: () => {
        this.successMessage = 'Category added successfully!';
        this.errorMessage = '';

        this.resetForm();
        this.loadCategories();
      },
      error: (error: any) => {
        console.error(error);
        this.errorMessage = 'Unable to add category.';
        this.successMessage = '';
      }
    });
  }

  // Load selected category into form
  editCategory(category: Category): void {
    this.editingCategoryId = category.categoryId;

    this.categoryForm = {
      categoryName: category.categoryName,
      description: category.description ?? ''
    };

    this.successMessage = '';
    this.errorMessage = '';
  }

  // PUT: Update category
  updateCategory(): void {
    if (this.editingCategoryId === null) {
      return;
    }

    const category = this.categories.find(
      c => c.categoryId === this.editingCategoryId
    );

    if (!category) {
      return;
    }

    const updatedData = {
      ...this.categoryForm,
      isActive: category.isActive
    };

    this.categoryService.updateCategory(
      this.editingCategoryId,
      updatedData
    ).subscribe({
      next: () => {
        this.successMessage = 'Category updated successfully!';
        this.errorMessage = '';

        this.editingCategoryId = null;
        this.resetForm();
        this.loadCategories();
      },
      error: (error: any) => {
        console.error(error);
        this.errorMessage = 'Unable to update category.';
        this.successMessage = '';
      }
    });
  }

  // DELETE: Delete category
  deleteCategory(id: number): void {
    if (!confirm('Are you sure you want to delete this category?')) {
      return;
    }

    this.categoryService.deleteCategory(id).subscribe({
      next: () => {
        this.successMessage = 'Category deleted successfully!';
        this.errorMessage = '';

        this.loadCategories();
      },
      error: (error: any) => {
        console.error(error);
        this.errorMessage = 'Unable to delete category.';
        this.successMessage = '';
      }
    });
  }

  // Clear form
  resetForm(): void {
    this.categoryForm = {
      categoryName: '',
      description: ''
    };
  }

  // Cancel editing
  cancelEdit(): void {
    this.editingCategoryId = null;
    this.resetForm();

    this.successMessage = '';
    this.errorMessage = '';
  }
}