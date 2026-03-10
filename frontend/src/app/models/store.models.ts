export interface Category {
  id: number;
  name: string;
  slug: string;
  description: string;
  isActive: boolean;
}

export interface ProductImage {
  id: number;
  imageUrl: string;
  isPrimary: boolean;
}

export interface Product {
  id: number;
  name: string;
  brand: string;
  price: number;
  description: string;
  stockQuantity: number;
  inStock: boolean;
  isFeatured: boolean;
  rating: number;
  ratingCount: number;
  categoryId: number;
  categoryName: string;
  images: ProductImage[];
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}

export interface ProductQueryParams {
  search?: string;
  categoryId?: number;
  sortBy?: 'popularity' | 'price_asc' | 'price_desc' | 'name';
  pageNumber?: number;
  pageSize?: number;
}

export interface ProductRatingRequest {
  reviewerName: string;
  rating: number;
  comment: string;
}

export interface CartItem {
  product: Product;
  quantity: number;
}

export interface CreateOrderItem {
  productId: number;
  quantity: number;
}

export interface CreateOrderRequest {
  customerName: string;
  phoneNumber: string;
  email: string;
  deliveryAddress: string;
  paymentOption: 'CashOnDelivery' | 'MobilePayment';
  items: CreateOrderItem[];
}

export interface Order {
  id: number;
  customerName: string;
  customerPhone: string;
  customerEmail: string;
  deliveryAddress: string;
  paymentOption: string;
  status: string;
  totalAmount: number;
  createdAtUtc: string;
  items: {
    productId: number;
    productName: string;
    quantity: number;
    unitPrice: number;
    totalPrice: number;
  }[];
}

export interface RepairRequest {
  customerName: string;
  customerPhone: string;
  customerEmail: string;
  phoneBrand: string;
  phoneModel: string;
  repairService: string;
  issueDescription: string;
  preferredDateUtc?: string;
}

export interface RepairTicket extends RepairRequest {
  id: number;
  status: string;
  createdAtUtc: string;
}

export interface PhoneSellRequest {
  customerName: string;
  customerPhone: string;
  customerEmail: string;
  phoneBrand: string;
  phoneModel: string;
  storageSize: string;
  condition: 'Excellent' | 'Good' | 'Fair' | 'Damaged';
  expectedPrice: number;
  imageUrls: string[];
  additionalNotes: string;
}

export interface PhoneSellTicket extends PhoneSellRequest {
  id: number;
  status: string;
  createdAtUtc: string;
}

export interface DashboardStats {
  totalProducts: number;
  totalOrders: number;
  newRepairRequests: number;
  newSellRequests: number;
  revenueTotal: number;
}

export interface AdminNotification {
  id: number;
  title: string;
  message: string;
  type: string;
  isRead: boolean;
  referenceId?: number;
  createdAtUtc: string;
}

export interface AuthRequest {
  email: string;
  password: string;
}

export interface AuthUser {
  id: number;
  fullName: string;
  email: string;
  role: string;
  isActive: boolean;
}

export interface AuthResponse {
  token: string;
  expiresAtUtc: string;
  user: AuthUser;
}

export interface UpsertCategoryRequest {
  name: string;
  description: string;
  isActive: boolean;
}

export interface UpsertProductRequest {
  name: string;
  brand: string;
  price: number;
  description: string;
  stockQuantity: number;
  isFeatured: boolean;
  categoryId: number;
  isActive: boolean;
  imageUrls: string[];
}