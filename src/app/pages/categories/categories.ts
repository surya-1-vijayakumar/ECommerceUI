
import {
  Component,
  OnInit,
  ChangeDetectorRef,
  inject
} from '@angular/core';

import { FormsModule } from '@angular/forms';
import { Category } from '../../models/category';
import { CategoryService } from '../../services/category.service';

@Component({
  selector: 'app-categories',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './categories.html',
  styleUrl: './categories.css'
})
export class Categories implements OnInit {

  private categoryService = inject(CategoryService);
  private cdr = inject(ChangeDetectorRef);

  categories: Category[] = [];

  categoryName = '';
  editingCategoryId: number | null = null;

  isLoading = false;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadCategories();
  }

  // GET: Load all categories
  loadCategories(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.categoryService.getCategories().subscribe({
      next: (data) => {
        this.categories = data;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Load Categories Error:', error);
        this.errorMessage = 'Unable to load categories.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  // POST: Add category
  addCategory(): void {
    if (!this.categoryName.trim()) {
      this.errorMessage = 'Enter a category name.';
      return;
    }

    const category = {
      categoryName: this.categoryName.trim()
    };

    this.categoryService.addCategory(category).subscribe({
      next: () => {
        this.successMessage = 'Category added successfully!';
        this.resetForm();
        this.loadCategories();
      },
      error: (error) => {
        console.error('Add Category Error:', error);
        this.errorMessage = 'Unable to add category.';
        this.cdr.detectChanges();
      }
    });
  }

  // Load category into form for editing
  editCategory(category: Category): void {
    this.editingCategoryId = category.categoryId;
    this.categoryName = category.categoryName;

    this.successMessage = '';
    this.errorMessage = '';

    this.cdr.detectChanges();
  }

  // PUT: Update category
  updateCategory(): void {
    if (
      this.editingCategoryId === null ||
      !this.categoryName.trim()
    ) {
      this.errorMessage = 'Enter a valid category name.';
      return;
    }

    const category: Category = {
      categoryId: this.editingCategoryId,
      categoryName: this.categoryName.trim()
    };

    this.categoryService.updateCategory(
      this.editingCategoryId,
      category
    ).subscribe({
      next: () => {
        this.successMessage = 'Category updated successfully!';
        this.resetForm();
        this.loadCategories();
      },
      error: (error) => {
        console.error('Update Category Error:', error);
        this.errorMessage = 'Unable to update category.';
        this.cdr.detectChanges();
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
        this.loadCategories();
      },
      error: (error) => {
        console.error('Delete Category Error:', error);
        this.errorMessage =
          'Unable to delete category. It may contain products.';
        this.cdr.detectChanges();
      }
    });
  }

  // Reset form
  resetForm(): void {
    this.categoryName = '';
    this.editingCategoryId = null;
    this.errorMessage = '';
    this.cdr.detectChanges();
  }
}
