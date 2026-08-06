export interface CatalogueCategory { id: number; name: string; slug: string; }
export interface CatalogueProduct { id: number; name: string; brand: string; price: number; description: string; categoryId: number; categoryName: string; imageUrl: string; featured?: boolean; }

export const catalogueCategories: CatalogueCategory[] = [
  { id: 1, name: 'Smartphones', slug: 'smartphones' }, { id: 2, name: 'Accessories', slug: 'accessories' }, { id: 3, name: 'Computing', slug: 'computing' }
];
export const catalogueProducts: CatalogueProduct[] = [
  { id: 1, name: 'iPhone 16 Pro', brand: 'Apple', price: 1199, description: 'Titanium design, pro camera system and all-day performance.', categoryId: 1, categoryName: 'Smartphones', imageUrl: 'https://images.pexels.com/photos/356056/pexels-photo-356056.jpeg', featured: true },
  { id: 2, name: 'Galaxy S25 Ultra', brand: 'Samsung', price: 1099, description: 'A powerful flagship with a large display and versatile cameras.', categoryId: 1, categoryName: 'Smartphones', imageUrl: 'https://images.pexels.com/photos/47261/pexels-photo-47261.jpeg', featured: true },
  { id: 3, name: 'Redmi Note 14 Pro', brand: 'Xiaomi', price: 349, description: 'A reliable everyday phone with a bright display and fast charging.', categoryId: 1, categoryName: 'Smartphones', imageUrl: 'https://images.pexels.com/photos/404280/pexels-photo-404280.jpeg', featured: true },
  { id: 4, name: 'Wireless Earbuds', brand: 'MikePhones Select', price: 49, description: 'Comfortable wireless audio for calls, music and travel.', categoryId: 2, categoryName: 'Accessories', imageUrl: 'https://images.pexels.com/photos/3780681/pexels-photo-3780681.jpeg', featured: true },
  { id: 5, name: '65W Fast Charger', brand: 'MikePhones Select', price: 29, description: 'Compact USB-C charging for compatible phones and laptops.', categoryId: 2, categoryName: 'Accessories', imageUrl: 'https://images.pexels.com/photos/4526412/pexels-photo-4526412.jpeg' },
  { id: 6, name: 'Protective Phone Case', brand: 'MikePhones Select', price: 19, description: 'Slim daily protection with a comfortable grip.', categoryId: 2, categoryName: 'Accessories', imageUrl: 'https://images.pexels.com/photos/607812/pexels-photo-607812.jpeg' },
  { id: 7, name: 'Business Laptop', brand: 'Lenovo', price: 799, description: 'Lightweight, capable computing for work and everyday tasks.', categoryId: 3, categoryName: 'Computing', imageUrl: 'https://images.pexels.com/photos/18105/pexels-photo.jpg', featured: true },
  { id: 8, name: 'Portable Power Bank', brand: 'MikePhones Select', price: 39, description: 'Reliable backup power for busy days away from a plug.', categoryId: 2, categoryName: 'Accessories', imageUrl: 'https://images.pexels.com/photos/4219865/pexels-photo-4219865.jpeg' }
];
