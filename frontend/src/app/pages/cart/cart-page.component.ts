import { CurrencyPipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { CartService } from '../../core/services/cart.service';
import { StoreApiService } from '../../core/services/store-api.service';
import { CreateOrderRequest } from '../../models/store.models';

@Component({
  selector: 'app-cart-page',
  standalone: true,
  imports: [CurrencyPipe, ReactiveFormsModule, RouterLink],
  templateUrl: './cart-page.component.html',
  styleUrl: './cart-page.component.scss'
})
export class CartPageComponent {
  private readonly cart = inject(CartService);
  private readonly api = inject(StoreApiService);
  private readonly fb = inject(FormBuilder);

  protected readonly placingOrder = signal(false);
  protected readonly placedOrderId = signal<number | null>(null);
  protected readonly items = computed(() => this.cart.items());
  protected readonly subtotal = computed(() => this.cart.subtotal());

  protected readonly checkoutForm = this.fb.nonNullable.group({
    customerName: ['', [Validators.required, Validators.maxLength(140)]],
    phoneNumber: ['', [Validators.required, Validators.maxLength(40)]],
    email: ['', [Validators.required, Validators.email]],
    deliveryAddress: ['', [Validators.required, Validators.maxLength(500)]],
    paymentOption: ['CashOnDelivery', Validators.required]
  });

  protected updateQuantity(productId: number, value: string): void {
    const quantity = Number(value);
    if (Number.isFinite(quantity)) {
      this.cart.updateQuantity(productId, quantity);
    }
  }

  protected removeItem(productId: number): void {
    this.cart.remove(productId);
  }

  protected checkout(): void {
    if (this.items().length === 0) {
      return;
    }

    if (this.checkoutForm.invalid) {
      this.checkoutForm.markAllAsTouched();
      return;
    }

    this.placingOrder.set(true);
    this.placedOrderId.set(null);

    const raw = this.checkoutForm.getRawValue();
    const payload: CreateOrderRequest = {
      ...raw,
      paymentOption: raw.paymentOption as 'CashOnDelivery' | 'MobilePayment',
      items: this.items().map((item) => ({
        productId: item.product.id,
        quantity: item.quantity
      }))
    };

    this.api.createOrder(payload).subscribe({
      next: (order) => {
        this.placingOrder.set(false);
        this.placedOrderId.set(order.id);
        this.cart.clear();
        this.checkoutForm.reset({ paymentOption: 'CashOnDelivery' });
      },
      error: () => {
        this.placingOrder.set(false);
      }
    });
  }
}
