import { Component, effect, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { NavbarComponent } from './shared/navbar/navbar.component';
import { FooterComponent } from './shared/footer/footer.component';
import { WhatsAppFabComponent } from './shared/whatsapp-fab/whatsapp-fab.component';

const THEME_STORAGE_KEY = 'mikephones-theme';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, NavbarComponent, FooterComponent, WhatsAppFabComponent],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected readonly darkTheme = signal(this.loadTheme());

  constructor() {
    effect(() => {
      const darkModeEnabled = this.darkTheme();
      document.body.classList.toggle('theme-dark', darkModeEnabled);
      localStorage.setItem(THEME_STORAGE_KEY, darkModeEnabled ? 'dark' : 'light');
    });
  }

  protected toggleTheme(): void {
    this.darkTheme.update((enabled) => !enabled);
  }

  private loadTheme(): boolean {
    const stored = localStorage.getItem(THEME_STORAGE_KEY);
    return stored === 'dark';
  }
}
