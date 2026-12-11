
import {
  Component,
  OnInit,
  OnDestroy,
  ChangeDetectorRef,
  inject
} from '@angular/core';

import { FormsModule } from '@angular/forms';
import { Product } from '../../models/product';
import { Category } from '../../models/category';

import { ProductService } from '../../services/product.service';
import { CategoryService } from '../../services/category.service';
import { CartService } from '../../services/cart.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home implements OnInit, OnDestroy {

  private productService = inject(ProductService);
  private categoryService = inject(CategoryService);
  private cartService = inject(CartService);
  private cdr = inject(ChangeDetectorRef);

  title = 'Welcome to E-Commerce';
  message = 'Shop your favourite products!';

  products: Product[] = [];
  categories: Category[] = [];

  searchText = '';
  selectedCategoryId: number | null = null;
  sortOption = 'default';
  statusFilter = 'all';

  errorMessage = '';
  successMessage = '';
  isLoading = false;

  productName = '';
  description = '';
  price: number | null = null;
  categoryId: number | null = null;
  isActive = true;

  editingProductId: number | null = null;
  editingStockQuantity = 0;

  // Filter by category
  get categoryFilteredProducts(): Product[] {
    if (this.selectedCategoryId === null) {
      return this.products;
    }

    return this.products.filter(
      product => product.categoryId === this.selectedCategoryId
    );
  }

  // Search by product name
  get filteredProducts(): Product[] {
    const search = this.searchText.trim().toLowerCase();

    return this.categoryFilteredProducts.filter(product =>
      product.productName.toLowerCase().includes(search)
    );
  }

  // Filter by active/inactive status
  get statusFilteredProducts(): Product[] {
    switch (this.statusFilter) {
      case 'active':
        return this.filteredProducts.filter(product => product.isActive);

      case 'inactive':
        return this.filteredProducts.filter(product => !product.isActive);

      default:
        return this.filteredProducts;
    }
  }

  // Sort products
  get displayedProducts(): Product[] {
    const result = [...this.statusFilteredProducts];

    switch (this.sortOption) {
      case 'priceLowToHigh':
        return result.sort((a, b) => a.price - b.price);

      case 'priceHighToLow':
        return result.sort((a, b) => b.price - a.price);

      case 'nameAToZ':
        return result.sort((a, b) =>
          a.productName.localeCompare(b.productName)
        );

      case 'nameZToA':
        return result.sort((a, b) =>
          b.productName.localeCompare(a.productName)
        );

      default:
        return result;
    }
  }

  ngOnInit(): void {
    this.loadProducts();
    this.loadCategories();
  }

  // GET: Load all products
  loadProducts(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.productService.getProducts().subscribe({
      next: (data) => {
        this.products = data;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Load Products Error:', error);
        this.errorMessage = 'Unable to load products.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  // GET: Load categories
  loadCategories(): void {
    this.categoryService.getCategories().subscribe({
      next: (data) => {
        this.categories = data;
        console.log('Categories received:', data);
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Load Categories Error:', error);
        this.errorMessage = 'Unable to load categories.';
        this.cdr.detectChanges();
      }
    });
  }

  // POST: Add product
  addProduct(): void {
    if (
      !this.productName.trim() ||
      this.price === null ||
      this.price <= 0 ||
      this.categoryId === null ||
      this.categoryId <= 0
    ) {
      this.errorMessage = 'Enter valid product details.';
      return;
    }

    const product = {
      productName: this.productName,
      description: this.description,
      price: this.price,
      categoryId: this.categoryId,
      isActive: this.isActive,
      stockQuantity: 0
    };

    this.productService.addProduct(product).subscribe({
      next: () => {
        this.successMessage = 'Product added successfully!';
        this.resetForm();
        this.loadProducts();
      },
      error: (error) => {
        console.error('Add Product Error:', error);
        this.errorMessage = 'Unable to add product.';
        this.cdr.detectChanges();
      }
    });
  }

  // Load product into edit form
  editProduct(product: Product): void {
    console.log('EDIT BUTTON CLICKED:', product);

    this.editingProductId = product.productId;
    this.productName = product.productName;
    this.description = product.description;
    this.price = product.price;
    this.categoryId = product.categoryId;
    this.isActive = product.isActive;
    this.editingStockQuantity = product.stockQuantity;

    this.successMessage = '';
    this.errorMessage = '';

    this.cdr.detectChanges();
  }

  // PUT: Update product
  updateProduct(): void {
    if (
      this.editingProductId === null ||
      !this.productName.trim() ||
      this.price === null ||
      this.price <= 0 ||
      this.categoryId === null ||
      this.categoryId <= 0
    ) {
      this.errorMessage = 'Enter valid product details.';
      return;
    }

    const product: Product = {
      productId: this.editingProductId,
      productName: this.productName,
      description: this.description,
      price: this.price,
      categoryId: this.categoryId,
      isActive: this.isActive,
      stockQuantity: this.editingStockQuantity
    };

    this.productService.updateProduct(
      this.editingProductId,
      product
    ).subscribe({
      next: () => {
        this.successMessage = 'Product updated successfully!';
        this.resetForm();
        this.loadProducts();
      },
      error: (error) => {
        console.error('Update Product Error:', error);
        this.errorMessage = 'Unable to update product.';
        this.cdr.detectChanges();
      }
    });
  }

  // DELETE: Delete product
  deleteProduct(id: number): void {
    if (!confirm('Are you sure you want to delete this product?')) {
      return;
    }

    this.productService.deleteProduct(id).subscribe({
      next: () => {
        this.successMessage = 'Product deleted successfully!';
        this.loadProducts();
      },
      error: (error) => {
        console.error('Delete Product Error:', error);
        this.errorMessage = 'Unable to delete product.';
        this.cdr.detectChanges();
      }
    });
  }

  // POST: Add product to cart
  addToCart(product: Product): void {
    if (!product.isActive) {
      this.errorMessage = 'This product is inactive.';
      return;
    }

    if (product.stockQuantity <= 0) {
      this.errorMessage = 'This product is out of stock.';
      return;
    }

    this.cartService.addToCart(product.productId, 1).subscribe({
      next: () => {
        this.successMessage =
          `${product.productName} added to cart successfully!`;

        this.errorMessage = '';
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Add to Cart Error:', error);
        this.errorMessage = 'Unable to add product to cart.';
        this.cdr.detectChanges();
      }
    });
  }

  // Reset product form
  resetForm(): void {
    this.productName = '';
    this.description = '';
    this.price = null;
    this.categoryId = null;
    this.isActive = true;
    this.editingProductId = null;
    this.editingStockQuantity = 0;
    this.errorMessage = '';

    this.cdr.detectChanges();
  }

  changeMessage(): void {
    this.message = 'Thank you for visiting!';
  }

  ngOnDestroy(): void {
    console.log('Home component destroyed');
  }
}
