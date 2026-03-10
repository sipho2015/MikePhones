import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnDestroy, Output, computed, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { CartService } from '../../core/services/cart.service';
import { AuthService } from '../../core/services/auth.service';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.scss'
})
export class NavbarComponent implements OnDestroy {
  @Input() isDarkTheme = false;
  @Output() themeToggle = new EventEmitter<void>();

  private readonly cart = inject(CartService);
  private readonly auth = inject(AuthService);

  protected readonly mobileOpen = signal(false);
  protected readonly cartCount = computed(() => this.cart.totalItems());
  protected readonly currentUser = toSignal(this.auth.user$, { initialValue: null });
  protected readonly shopName = environment.shopName;
  protected readonly logoSrc = signal('/mikephones-logo.png');
  protected readonly showLogoImage = signal(true);
  private readonly logoCandidates = ['/mikephones-logo.png', '/mikephones-logo.jpg', '/mikephones-logo.webp'];
  private retryHandle: ReturnType<typeof setTimeout> | null = null;

  protected toggleMobileMenu(): void {
    this.mobileOpen.update((state) => !state);
  }

  protected closeMobileMenu(): void {
    this.mobileOpen.set(false);
  }

  protected logout(): void {
    this.auth.logout();
    this.closeMobileMenu();
  }

  protected isAdmin(): boolean {
    return this.auth.isAdmin();
  }

  protected toggleTheme(): void {
    this.themeToggle.emit();
  }

  protected onLogoLoad(): void {
    this.showLogoImage.set(true);
    this.clearRetry();
  }

  protected onLogoError(): void {
    const currentLogo = this.logoSrc();
    const currentIndex = this.logoCandidates.indexOf(currentLogo);
    const nextIndex = currentIndex + 1;

    if (nextIndex < this.logoCandidates.length) {
      this.logoSrc.set(this.logoCandidates[nextIndex]);
      return;
    }

    this.showLogoImage.set(false);
    this.scheduleRetry();
  }

  private scheduleRetry(): void {
    if (this.retryHandle) {
      return;
    }

    this.retryHandle = setTimeout(() => {
      this.retryHandle = null;
      this.logoSrc.set(this.logoCandidates[0]);
      this.showLogoImage.set(true);
    }, 3000);
  }

  private clearRetry(): void {
    if (!this.retryHandle) {
      return;
    }

    clearTimeout(this.retryHandle);
    this.retryHandle = null;
  }

  ngOnDestroy(): void {
    this.clearRetry();
  }
}
