import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Transaction, AddTransactionRequest } from '../models/transaction.model';
import { Budget, ReportSummary } from '../models/budget.model';

@Injectable({
  providedIn: 'root'
})
export class FinanceService {
  private apiUrl = 'http://localhost:63581/api'; // HTTP port from launchSettings.json

  constructor(private http: HttpClient) { }

  // Transactions
  getTransactions(startDate?: string, endDate?: string, category?: string): Observable<Transaction[]> {
    let query = `${this.apiUrl}/transactions?`;
    if (startDate) query += `startDate=${startDate}&`;
    if (endDate) query += `endDate=${endDate}&`;
    if (category) query += `category=${category}`;
    return this.http.get<Transaction[]>(query);
  }

  addTransaction(tx: AddTransactionRequest): Observable<Transaction> {
    return this.http.post<Transaction>(`${this.apiUrl}/transactions`, tx);
  }

  deleteTransaction(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/transactions/${id}`);
  }

  // Budgets
  setBudget(budget: Budget): Observable<Budget> {
    return this.http.post<Budget>(`${this.apiUrl}/budgets`, budget);
  }

  getBudgets(): Observable<Budget[]> {
    return this.http.get<Budget[]>(`${this.apiUrl}/budgets`);
  }

  // Reports
  getSummary(year: number, month: number): Observable<ReportSummary> {
    return this.http.get<ReportSummary>(`${this.apiUrl}/reports/summary?year=${year}&month=${month}`);
  }
}
