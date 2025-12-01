import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class OfficerService {
  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) { }

  getAssignedLoanRequests(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/officer/assigned-loan-requests`);
  }

  getAssignedBackgroundVerifications(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/officer/assigned-background-verifications`);
  }

  getAssignedLoanVerifications(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/officer/assigned-loan-verifications`);
  }

  updateBackgroundVerification(id: number, updateData: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/officer/background-verifications/${id}/update`, updateData);
  }

  updateLoanVerification(id: number, updateData: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/officer/loan-verifications/${id}/update`, updateData);
  }

  getHelpReports(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/officer/help-reports`);
  }
}