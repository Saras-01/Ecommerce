import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Customer {
  userId: number;
  name: string;
  email: string;
  isApproved: boolean;
  isActive: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class CustomerApprovalService {

  private apiUrl = 'https://localhost:7099/api/CustomerApproval';

  constructor(private http: HttpClient) {}

  // Get all customers
  getAllCustomers(): Observable<Customer[]> {
    return this.http.get<Customer[]>(`${this.apiUrl}/all`);
  }

  // Get pending customers
  getPendingCustomers(): Observable<Customer[]> {
    return this.http.get<Customer[]>(`${this.apiUrl}/pending`);
  }

  // Approve customer
  approveCustomer(userId: number): Observable<{ message: string }> {
    return this.http.put<{ message: string }>(
      `${this.apiUrl}/approve/${userId}`,
      {}
    );
  }
}