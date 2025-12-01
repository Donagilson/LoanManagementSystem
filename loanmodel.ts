export enum LoanType {
  Personal = 'Personal',
  Home = 'Home',
  Car = 'Car',
  Education = 'Education',
  Business = 'Business'
}

export enum LoanStatus {
  Draft = 'Draft',
  Submitted = 'Submitted',
  UnderReview = 'UnderReview',
  BackgroundCheck = 'BackgroundCheck',
  Approved = 'Approved',
  Rejected = 'Rejected',
  Disbursed = 'Disbursed'
}

export interface LoanApplication {
  id: number;
  customerId: number;
  loanType: LoanType;
  loanAmount: number;
  loanTermMonths: number;
  interestRate: number;
  purpose: string;
  description: string;
  status: LoanStatus;
  applicationDate: string;
  reviewDate?: string;
  approvalDate?: string;
  rejectionReason?: string;
  customerName?: string;
}

export interface LoanApplicationRequest {
  loanType: string;
  loanAmount: number;
  loanTermMonths: number;
  purpose: string;
  description?: string;
}