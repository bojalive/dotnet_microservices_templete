export interface AdminUser {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
  isActive: boolean;
  lastLoginAt: string | null;
  createdAt: string;
}

export interface PagedUsers {
  items: AdminUser[];
  totalCount: number;
  page: number;
  pageSize: number;
}
