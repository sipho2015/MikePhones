import { CommonModule } from '@angular/common';
import { Component, OnDestroy, signal } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.scss'
})
export class NavbarComponent implements OnDestroy {
  protected readonly mobileOpen = signal(false);
  protected readonly shopName = 'MikePhones Electronics';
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
