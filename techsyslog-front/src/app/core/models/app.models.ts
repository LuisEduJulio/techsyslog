export interface ApiResult<T> {
  success: boolean;
  message: string;
  data: T | null;
}

export interface User {
  id: string;
  name: string;
  email: string;
  createdAtUtc: string;
}

export interface AuthToken {
  accessToken: string;
  expiresAtUtc: string;
  user: User;
}

export interface DeliveryAddress {
  zipCode: string;
  street: string;
  number: string;
  neighborhood: string;
  city: string;
  state: string;
}

export interface OrderItem {
  productId: string;
  productName: string;
  ean: string;
  quantity: number;
  unitPrice: number;
  totalPrice: number;
}

export interface OrderSelectItem {
  id: string;
  orderNumber: string;
  createdAtUtc: string;
}

export interface Order {
  id: string;
  orderNumber: string;
  customerName: string;
  whatsAppPhone: string;
  whatsAppPhoneFormatted: string;
  description: string;
  value: number;
  deliveryAddress: DeliveryAddress;
  items: OrderItem[];
  status: 'Pending' | 'InAttendance' | 'Finished' | 'Cancelled';
  finishedAtUtc: string | null;
  createdByUserId: string;
  createdAtUtc: string;
  updatedAtUtc: string;
}

export interface Product {
  id: string;
  ean: string;
  name: string;
  value: number;
  stock: number;
  status: 'Active' | 'Inactive';
  createdAtUtc: string;
}

export interface NotificationItem {
  id: string;
  type: string;
  title: string;
  message: string;
  orderId: string | null;
  orderNumber: string | null;
  createdAtUtc: string;
  isRead: boolean;
}

export interface CepAddress {
  zipCode: string;
  street: string;
  neighborhood: string;
  city: string;
  state: string;
}

export interface PagedResult<T> {
  items: T[];
  total: number;
}

export interface DashboardSummary {
  totalOrders: number;
  pendingOrders: number;
  deliveredOrders: number;
  unreadNotifications: number;
}
