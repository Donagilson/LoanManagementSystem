export enum UserRole {
  Admin = 'Admin',
  Customer = 'Customer',
  LoanOfficer = 'LoanOfficer'
}

export enum ApprovalStatus {
  Pending = 'Pending',
  Approved = 'Approved',
  Rejected = 'Rejected'
}

export interface User {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  role: UserRole;
  phoneNumber: string;
  status?: ApprovalStatus;
  createdAt: string;
  lastLogin: string;
  token?: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface CustomerRegistration {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  phoneNumber: string;
}

export interface OfficerRegistration {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  phoneNumber: string;
}

export interface ChangePassword {
  currentPassword: string;
  newPassword: string;
  confirmPassword: string;
}