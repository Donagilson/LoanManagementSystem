import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { LoanApplication, LoanApplicationRequest } from '../models/loan.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class CustomerService {
  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) { }

  getProfile(): Observable<any> {
    return this.http.get(`${this.apiUrl}/customer/profile`);
  }

  updateProfile(profileData: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/customer/profile`, profileData);
  }

  applyForLoan(loanData: LoanApplicationRequest): Observable<any> {
    return this.http.post(`${this.apiUrl}/customer/apply-loan`, loanData);
  }

  getMyLoanApplications(): Observable<LoanApplication[]> {
    return this.http.get<LoanApplication[]>(`${this.apiUrl}/customer/loan-applications`);
  }

  getLoanApplicationDetails(id: number): Observable<LoanApplication> {
    return this.http.get<LoanApplication>(`${this.apiUrl}/customer/loan-applications/${id}`);
  }

  getHelpSection(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/customer/help-section`);
  }

  createHelpReport(reportData: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/customer/help-report`, reportData);
  }

  getFeedbackQuestions(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/customer/feedback-questions`);
  }

  submitFeedback(feedbackData: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/customer/submit-feedback`, feedbackData);
  }
}