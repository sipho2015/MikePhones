import { CurrencyPipe, NgClass } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { RouterLink } from '@angular/router';
import { CartService } from '../../core/services/cart.service';
import { StoreApiService } from '../../core/services/store-api.service';
import { Category, Product, ProductQueryParams } from '../../models/store.models';

@Component({
  selector: 'app-shop-page',
  standalone: true,
  imports: [CurrencyPipe, FormsModule, NgClass, RouterLink],
  templateUrl: './shop-page.component.html',
  styleUrl: './shop-page.component.scss'
})
export class ShopPageComponent implements OnInit {
  private readonly api = inject(StoreApiService);
  private readonly cart = inject(CartService);
  private readonly route = inject(ActivatedRoute);

  protected readonly products = signal<Product[]>([]);
  protected readonly categories = signal<Category[]>([]);
  protected readonly loading = signal(true);
  protected readonly totalPages = signal(1);
  protected readonly currentPage = signal(1);
  protected readonly errorMessage = signal('');

  protected search = '';
  protected selectedCategoryId?: number;
  protected sortBy: ProductQueryParams['sortBy'] = 'popularity';

  protected ratingForm: Record<number, { open: boolean; reviewerName: string; rating: number; comment: string }> = {};

  ngOnInit(): void {
    this.loadCategories();
  }

  protected loadProducts(page = 1): void {
    this.loading.set(true);
    this.errorMessage.set('');

    this.api.getProducts({
      search: this.search || undefined,
      categoryId: this.selectedCategoryId,
      sortBy: this.sortBy,
      pageNumber: page,
      pageSize: 12
    }).subscribe({
      next: (result) => {
        this.products.set(result.items);
        this.totalPages.set(result.totalPages || 1);
        this.currentPage.set(result.pageNumber || page);
        this.loading.set(false);
      },
      error: () => {
        this.products.set([]);
        this.totalPages.set(1);
        this.currentPage.set(1);
        this.errorMessage.set('Could not load products. Please check that the backend API is running and try again.');
        this.loading.set(false);
      }
    });
  }

  protected addToCart(product: Product): void {
    this.cart.addToCart(product, 1);
  }

  protected filterByCategory(categoryId?: number): void {
    this.selectedCategoryId = categoryId;
    this.loadProducts(1);
  }

  protected resetFilters(): void {
    this.search = '';
    this.selectedCategoryId = undefined;
    this.sortBy = 'popularity';
    this.loadProducts(1);
  }

  protected updateSort(): void {
    this.loadProducts(1);
  }

  protected prevPage(): void {
    const page = this.currentPage();
    if (page > 1) {
      this.loadProducts(page - 1);
    }
  }

  protected nextPage(): void {
    const page = this.currentPage();
    if (page < this.totalPages()) {
      this.loadProducts(page + 1);
    }
  }

  protected toggleRating(productId: number): void {
    const existing = this.ratingForm[productId] ?? { open: false, reviewerName: '', rating: 5, comment: '' };
    this.ratingForm = {
      ...this.ratingForm,
      [productId]: { ...existing, open: !existing.open }
    };
  }

  protected submitRating(productId: number): void {
    const formState = this.ratingForm[productId];
    if (!formState?.reviewerName || !formState.rating) {
      return;
    }

    this.api.addProductRating(productId, {
      reviewerName: formState.reviewerName,
      rating: formState.rating,
      comment: formState.comment
    }).subscribe({
      next: () => {
        this.ratingForm = {
          ...this.ratingForm,
          [productId]: { open: false, reviewerName: '', rating: 5, comment: '' }
        };
        this.loadProducts(this.currentPage());
      }
    });
  }

  private loadCategories(): void {
    this.api.getCategories().subscribe({
      next: (categories) => {
        this.categories.set(categories.filter((category) => category.isActive));

        const accessoriesOnly = this.route.snapshot.data['accessoriesOnly'] === true;
        if (accessoriesOnly) {
          const accessoriesCategory = categories.find((category) => category.slug === 'accessories');
          this.selectedCategoryId = accessoriesCategory?.id;
        }

        this.loadProducts(1);
      },
      error: () => this.loadProducts(1)
    });
  }
}
