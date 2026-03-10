import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AdminNotification,
  Category,
  CreateOrderRequest,
  DashboardStats,
  Order,
  PagedResult,
  PhoneSellRequest,
  PhoneSellTicket,
  Product,
  ProductQueryParams,
  ProductRatingRequest,
  RepairRequest,
  RepairTicket,
  UpsertCategoryRequest,
  UpsertProductRequest
} from '../../models/store.models';
import { AuthService } from './auth.service';

@Injectable({ providedIn: 'root' })
export class StoreApiService {
  private readonly http = inject(HttpClient);
  private readonly authService = inject(AuthService);
  private readonly baseUrl = environment.apiBaseUrl;

  getCategories(): Observable<Category[]> {
    return this.http.get<Category[]>(`${this.baseUrl}/categories`);
  }

  createCategory(payload: UpsertCategoryRequest): Observable<Category> {
    return this.http.post<Category>(`${this.baseUrl}/categories`, payload, { headers: this.adminHeaders() });
  }

  updateCategory(id: number, payload: UpsertCategoryRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/categories/${id}`, payload, { headers: this.adminHeaders() });
  }

  deleteCategory(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/categories/${id}`, { headers: this.adminHeaders() });
  }

  getProducts(query: ProductQueryParams = {}): Observable<PagedResult<Product>> {
    let params = new HttpParams();

    if (query.search) {
      params = params.set('search', query.search);
    }

    if (query.categoryId) {
      params = params.set('categoryId', query.categoryId.toString());
    }

    params = params
      .set('sortBy', query.sortBy ?? 'popularity')
      .set('pageNumber', (query.pageNumber ?? 1).toString())
      .set('pageSize', (query.pageSize ?? 12).toString());

    return this.http.get<PagedResult<Product>>(`${this.baseUrl}/products`, { params });
  }

  getFeaturedProducts(count = 8): Observable<Product[]> {
    return this.http.get<Product[]>(`${this.baseUrl}/products/featured`, {
      params: new HttpParams().set('count', count.toString())
    });
  }

  createProduct(payload: UpsertProductRequest): Observable<Product> {
    return this.http.post<Product>(`${this.baseUrl}/products`, payload, { headers: this.adminHeaders() });
  }

  updateProduct(id: number, payload: UpsertProductRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/products/${id}`, payload, { headers: this.adminHeaders() });
  }

  deleteProduct(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/products/${id}`, { headers: this.adminHeaders() });
  }

  addProductRating(productId: number, payload: ProductRatingRequest): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/products/${productId}/ratings`, payload);
  }

  createOrder(payload: CreateOrderRequest): Observable<Order> {
    return this.http.post<Order>(`${this.baseUrl}/orders`, payload);
  }

  getOrders(): Observable<Order[]> {
    return this.http.get<Order[]>(`${this.baseUrl}/orders`, { headers: this.adminHeaders() });
  }

  updateOrderStatus(id: number, status: string): Observable<void> {
    return this.http.patch<void>(`${this.baseUrl}/orders/${id}/status`, { status }, { headers: this.adminHeaders() });
  }

  createRepairRequest(payload: RepairRequest): Observable<RepairTicket> {
    return this.http.post<RepairTicket>(`${this.baseUrl}/repairs`, payload);
  }

  getRepairRequests(): Observable<RepairTicket[]> {
    return this.http.get<RepairTicket[]>(`${this.baseUrl}/repairs`, { headers: this.adminHeaders() });
  }

  updateRepairStatus(id: number, status: string): Observable<void> {
    return this.http.patch<void>(`${this.baseUrl}/repairs/${id}/status`, { status }, { headers: this.adminHeaders() });
  }

  createSellPhoneRequest(payload: PhoneSellRequest): Observable<PhoneSellTicket> {
    return this.http.post<PhoneSellTicket>(`${this.baseUrl}/sellphones`, payload);
  }

  getSellPhoneRequests(): Observable<PhoneSellTicket[]> {
    return this.http.get<PhoneSellTicket[]>(`${this.baseUrl}/sellphones`, { headers: this.adminHeaders() });
  }

  updateSellPhoneStatus(id: number, status: string): Observable<void> {
    return this.http.patch<void>(`${this.baseUrl}/sellphones/${id}/status`, { status }, { headers: this.adminHeaders() });
  }

  getDashboardStats(): Observable<DashboardStats> {
    return this.http.get<DashboardStats>(`${this.baseUrl}/dashboard/stats`, { headers: this.adminHeaders() });
  }

  getNotifications(count = 50): Observable<AdminNotification[]> {
    return this.http.get<AdminNotification[]>(`${this.baseUrl}/notifications`, {
      headers: this.adminHeaders(),
      params: new HttpParams().set('count', count.toString())
    });
  }

  markNotificationRead(id: number): Observable<void> {
    return this.http.patch<void>(`${this.baseUrl}/notifications/${id}/read`, {}, { headers: this.adminHeaders() });
  }

  private adminHeaders(): HttpHeaders {
    return this.authService.authHeaders();
  }
}