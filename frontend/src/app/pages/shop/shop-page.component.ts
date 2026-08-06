import { CurrencyPipe, NgClass } from '@angular/common';
import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { catalogueCategories, catalogueProducts } from '../../data/catalogue';

@Component({ selector: 'app-shop-page', standalone: true, imports: [CurrencyPipe, FormsModule, NgClass, RouterLink], templateUrl: './shop-page.component.html', styleUrl: './shop-page.component.scss' })
export class ShopPageComponent {
  protected readonly categories = catalogueCategories;
  protected readonly selectedCategoryId = signal<number | undefined>(undefined);
  protected search = '';
  protected sortBy: 'price_asc' | 'price_desc' | 'name' = 'name';
  protected products() {
    const search = this.search.toLowerCase().trim();
    const selected = this.selectedCategoryId();
    return [...catalogueProducts]
      .filter((product) => !selected || product.categoryId === selected)
      .filter((product) => !search || `${product.name} ${product.brand} ${product.categoryName}`.toLowerCase().includes(search))
      .sort((a, b) => this.sortBy === 'price_asc' ? a.price - b.price : this.sortBy === 'price_desc' ? b.price - a.price : a.name.localeCompare(b.name));
  }

  constructor(route: ActivatedRoute) {
    if (route.snapshot.data['accessoriesOnly']) this.selectedCategoryId.set(2);
  }
  protected filterByCategory(id?: number): void { this.selectedCategoryId.set(id); }
  protected resetFilters(): void { this.search = ''; this.sortBy = 'name'; this.selectedCategoryId.set(undefined); }
}
