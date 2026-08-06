import { CurrencyPipe } from '@angular/common';
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { catalogueProducts } from '../../data/catalogue';

@Component({
  selector: 'app-home-page',
  standalone: true,
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './home-page.component.html',
  styleUrl: './home-page.component.scss'
})
export class HomePageComponent {
  protected readonly featuredProducts = catalogueProducts.filter((product) => product.featured);
  protected readonly spotlightDeals = [
    {
      badge: 'Limited Today',
      title: 'Flash Accessory Deals',
      description: 'Save up to 25% on chargers, cables, covers, and audio gear.',
      route: '/accessories',
      cta: 'Shop Deals'
    },
    {
      badge: 'Quick Service',
      title: 'Same-Day Screen Repairs',
      description: 'Book before noon and get priority turnaround on selected models.',
      route: '/repairs',
      cta: 'Book Repair'
    },
    {
      badge: 'Trade-In Boost',
      title: 'Extra Value On Old Phones',
      description: 'Trade in your used phone and get bonus value towards a new device.',
      route: '/sell-phone',
      cta: 'Sell Phone'
    }
  ];
  protected readonly categories = [
    {
      title: 'Smartphones',
      description: 'Latest Android phones, iPhones, and flagship launches from trusted brands.',
      linkLabel: 'View Phones',
      route: '/shop',
      imageUrl: 'https://images.pexels.com/photos/788946/pexels-photo-788946.jpeg'
    },
    {
      title: 'Accessories',
      description: 'Premium chargers, cables, earbuds, cases, and power banks built to last.',
      linkLabel: 'View Accessories',
      route: '/accessories',
      imageUrl: 'https://images.pexels.com/photos/4526412/pexels-photo-4526412.jpeg'
    },
    {
      title: 'Computing',
      description: 'Lightweight laptops and electronics for work, business, and daily productivity.',
      linkLabel: 'View Laptops',
      route: '/shop',
      imageUrl: 'https://images.pexels.com/photos/18105/pexels-photo.jpg'
    }
  ];

  protected readonly shoppingFeatures = [
    {
      title: 'Free Delivery',
      description: 'Fast same-day city delivery on qualifying orders.'
    },
    {
      title: 'Self Pickup',
      description: 'Reserve online and collect directly from our store.'
    },
    {
      title: 'Warranty',
      description: 'Selected devices include warranty-backed peace of mind.'
    }
  ];

  protected readonly whyChooseUs = [
    {
      title: 'Certified Technicians',
      description: 'Experienced repair experts handling diagnostics and component replacement with care.'
    },
    {
      title: 'Transparent Pricing',
      description: 'Straight pricing, no hidden costs, and clear updates through every order stage.'
    },
    {
      title: 'Trusted Device Trade-Ins',
      description: 'Fast, fair phone valuation with secure data-handling standards for used devices.'
    }
  ];

  protected readonly customerReviews = [
    {
      name: 'Tawanda M.',
      review: 'Great product quality and quick delivery. The whole process felt premium and smooth.'
    },
    {
      name: 'Ruth N.',
      review: 'Booked a repair online and got updates fast. Service team was professional from start to finish.'
    },
    {
      name: 'Kelvin S.',
      review: 'Trade-in was easy and transparent. I got fair value and upgraded the same day.'
    }
  ];

}
