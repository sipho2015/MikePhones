import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { FormsModule } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { AuthService } from '../../core/services/auth.service';
import { StoreApiService } from '../../core/services/store-api.service';
import {
  AdminNotification,
  Category,
  DashboardStats,
  Order,
  PhoneSellTicket,
  Product,
  RepairTicket,
  UpsertCategoryRequest
} from '../../models/store.models';

@Component({
  selector: 'app-admin-dashboard-page',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, CurrencyPipe, DatePipe],
  templateUrl: './admin-dashboard-page.component.html',
  styleUrl: './admin-dashboard-page.component.scss'
})
export class AdminDashboardPageComponent implements OnInit {
  private readonly api = inject(StoreApiService);
  private readonly auth = inject(AuthService);
  private readonly fb = inject(FormBuilder);

  protected readonly activeTab = signal<'products' | 'categories' | 'orders' | 'repairs' | 'sell' | 'notifications'>('products');
  protected readonly loading = signal(false);
  protected readonly authError = signal('');

  protected readonly stats = signal<DashboardStats | null>(null);
  protected readonly products = signal<Product[]>([]);
  protected readonly categories = signal<Category[]>([]);
  protected readonly orders = signal<Order[]>([]);
  protected readonly repairs = signal<RepairTicket[]>([]);
  protected readonly sellRequests = signal<PhoneSellTicket[]>([]);
  protected readonly notifications = signal<AdminNotification[]>([]);

  protected readonly orderStatuses = ['Pending', 'Confirmed', 'Packed', 'OutForDelivery', 'Delivered', 'Cancelled'];
  protected readonly requestStatuses = ['New', 'UnderReview', 'Approved', 'Rejected', 'Completed'];

  protected readonly isAdmin = computed(() => this.auth.isAdmin());

  protected readonly loginForm = this.fb.nonNullable.group({
    email: ['admin@mikephones.com', [Validators.required, Validators.email]],
    password: ['Admin@12345', Validators.required]
  });

  protected readonly categoryForm = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(120)]],
    description: ['', [Validators.maxLength(600)]],
    isActive: [true]
  });

  protected readonly productForm = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(160)]],
    brand: ['', [Validators.required, Validators.maxLength(120)]],
    price: [0, [Validators.required, Validators.min(1)]],
    description: ['', [Validators.maxLength(2000)]],
    stockQuantity: [0, [Validators.required, Validators.min(0)]],
    isFeatured: [false],
    categoryId: [0, [Validators.required, Validators.min(1)]],
    isActive: [true],
    imageUrlsText: ['']
  });

  protected readonly editingProductId = signal<number | null>(null);

  ngOnInit(): void {
    if (this.auth.isAdmin()) {
      this.loadDashboard();
    }
  }

  protected login(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.authError.set('');

    this.auth.login(this.loginForm.getRawValue()).subscribe({
      next: (response) => {
        if (response.user.role !== 'Admin') {
          this.authError.set('This account is not an admin account.');
          this.auth.logout();
          return;
        }

        this.loadDashboard();
      },
      error: (error: unknown) => {
        if (error instanceof HttpErrorResponse) {
          if (error.status === 401) {
            this.authError.set('Invalid admin credentials.');
            return;
          }

          if (error.status === 0) {
            this.authError.set('Cannot reach API. Start backend and confirm CORS for this frontend port.');
            return;
          }
        }

        this.authError.set('Login failed. Please try again.');
      }
    });
  }

  protected logout(): void {
    this.auth.logout();
    this.stats.set(null);
  }

  protected setTab(tab: 'products' | 'categories' | 'orders' | 'repairs' | 'sell' | 'notifications'): void {
    this.activeTab.set(tab);
  }

  protected submitCategory(): void {
    if (this.categoryForm.invalid) {
      this.categoryForm.markAllAsTouched();
      return;
    }

    const payload: UpsertCategoryRequest = this.categoryForm.getRawValue();
    this.api.createCategory(payload).subscribe({
      next: () => {
        this.categoryForm.reset({ isActive: true, name: '', description: '' });
        this.reloadCoreLists();
      }
    });
  }

  protected deleteCategory(categoryId: number): void {
    this.api.deleteCategory(categoryId).subscribe({
      next: () => this.reloadCoreLists()
    });
  }

  protected submitProduct(): void {
    if (this.productForm.invalid) {
      this.productForm.markAllAsTouched();
      return;
    }

    const { imageUrlsText, ...raw } = this.productForm.getRawValue();
    const payload = {
      ...raw,
      imageUrls: imageUrlsText
        .split(/\r?\n|,/) 
        .map((value) => value.trim())
        .filter((value) => !!value)
    };

    const editingId = this.editingProductId();

    if (editingId) {
      this.api.updateProduct(editingId, payload).subscribe({
        next: () => {
          this.resetProductForm();
          this.reloadCoreLists();
        }
      });
    } else {
      this.api.createProduct(payload).subscribe({
        next: () => {
          this.resetProductForm();
          this.reloadCoreLists();
        }
      });
    }
  }

  protected editProduct(product: Product): void {
    this.editingProductId.set(product.id);
    this.productForm.reset({
      name: product.name,
      brand: product.brand,
      price: product.price,
      description: product.description,
      stockQuantity: product.stockQuantity,
      isFeatured: product.isFeatured,
      categoryId: product.categoryId,
      isActive: true,
      imageUrlsText: product.images.map((image) => image.imageUrl).join('\n')
    });
  }

  protected resetProductForm(): void {
    this.editingProductId.set(null);
    this.productForm.reset({
      name: '',
      brand: '',
      price: 0,
      description: '',
      stockQuantity: 0,
      isFeatured: false,
      categoryId: 0,
      isActive: true,
      imageUrlsText: ''
    });
  }

  protected deleteProduct(id: number): void {
    this.api.deleteProduct(id).subscribe({
      next: () => this.reloadCoreLists()
    });
  }

  protected updateOrderStatus(orderId: number, status: string): void {
    this.api.updateOrderStatus(orderId, status).subscribe({ next: () => this.loadOrders() });
  }

  protected updateRepairStatus(repairId: number, status: string): void {
    this.api.updateRepairStatus(repairId, status).subscribe({ next: () => this.loadRepairs() });
  }

  protected updateSellStatus(requestId: number, status: string): void {
    this.api.updateSellPhoneStatus(requestId, status).subscribe({ next: () => this.loadSellRequests() });
  }

  protected markNotificationRead(id: number): void {
    this.api.markNotificationRead(id).subscribe({ next: () => this.loadNotifications() });
  }

  private loadDashboard(): void {
    this.loading.set(true);

    forkJoin({
      stats: this.api.getDashboardStats(),
      categories: this.api.getCategories(),
      products: this.api.getProducts({ pageNumber: 1, pageSize: 60, sortBy: 'popularity' }),
      orders: this.api.getOrders(),
      repairs: this.api.getRepairRequests(),
      sell: this.api.getSellPhoneRequests(),
      notifications: this.api.getNotifications(50)
    }).subscribe({
      next: (result) => {
        this.stats.set(result.stats);
        this.categories.set(result.categories);
        this.products.set(result.products.items);
        this.orders.set(result.orders);
        this.repairs.set(result.repairs);
        this.sellRequests.set(result.sell);
        this.notifications.set(result.notifications);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.authError.set('Failed to load admin data. Confirm API is running and credentials are valid.');
      }
    });
  }

  private reloadCoreLists(): void {
    this.api.getCategories().subscribe((categories) => this.categories.set(categories));
    this.api.getProducts({ pageNumber: 1, pageSize: 60 }).subscribe((products) => this.products.set(products.items));
    this.api.getDashboardStats().subscribe((stats) => this.stats.set(stats));
  }

  private loadOrders(): void {
    this.api.getOrders().subscribe((orders) => this.orders.set(orders));
    this.api.getDashboardStats().subscribe((stats) => this.stats.set(stats));
  }

  private loadRepairs(): void {
    this.api.getRepairRequests().subscribe((repairs) => this.repairs.set(repairs));
    this.api.getDashboardStats().subscribe((stats) => this.stats.set(stats));
  }

  private loadSellRequests(): void {
    this.api.getSellPhoneRequests().subscribe((requests) => this.sellRequests.set(requests));
    this.api.getDashboardStats().subscribe((stats) => this.stats.set(stats));
  }

  private loadNotifications(): void {
    this.api.getNotifications().subscribe((notifications) => this.notifications.set(notifications));
  }
}
