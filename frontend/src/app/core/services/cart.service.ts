import { Injectable, signal } from '@angular/core';
import { CartItem, Product } from '../../models/store.models';

const CART_KEY = 'mikephones-cart';

@Injectable({ providedIn: 'root' })
export class CartService {
  readonly items = signal<CartItem[]>(this.readFromStorage());

  readonly totalItems = () => this.items().reduce((sum, item) => sum + item.quantity, 0);
  readonly subtotal = () => this.items().reduce((sum, item) => sum + item.product.price * item.quantity, 0);

  addToCart(product: Product, quantity = 1): void {
    const currentItems = this.items();
    const existing = currentItems.find((item) => item.product.id === product.id);

    if (existing) {
      existing.quantity += quantity;
      this.items.set([...currentItems]);
    } else {
      this.items.set([...currentItems, { product, quantity }]);
    }

    this.persist();
  }

  updateQuantity(productId: number, quantity: number): void {
    if (quantity <= 0) {
      this.remove(productId);
      return;
    }

    this.items.set(
      this.items().map((item) =>
        item.product.id === productId ? { ...item, quantity } : item
      )
    );
    this.persist();
  }

  remove(productId: number): void {
    this.items.set(this.items().filter((item) => item.product.id !== productId));
    this.persist();
  }

  clear(): void {
    this.items.set([]);
    this.persist();
  }

  private persist(): void {
    localStorage.setItem(CART_KEY, JSON.stringify(this.items()));
  }

  private readFromStorage(): CartItem[] {
    const raw = localStorage.getItem(CART_KEY);
    if (!raw) {
      return [];
    }

    try {
      const parsed = JSON.parse(raw) as CartItem[];
      return Array.isArray(parsed) ? parsed : [];
    } catch {
      return [];
    }
  }
}