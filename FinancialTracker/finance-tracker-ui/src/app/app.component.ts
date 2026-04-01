import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { FinanceService } from './services/finance.service';
import { Transaction, AddTransactionRequest } from './models/transaction.model';
import { Budget, ReportSummary } from './models/budget.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule, HttpClientModule],
  providers: [FinanceService],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  transactions: Transaction[] = [];
  budgets: Budget[] = [];
  summary: ReportSummary | null = null;

  newTransaction: AddTransactionRequest = {
    type: 'Income',
    amount: 0,
    category: '',
    date: new Date()
  };

  newBudget: Budget = {
    category: '',
    monthlyLimit: 0
  };

  constructor(private financeService: FinanceService) {}

  ngOnInit() {
    this.loadData();
  }

  loadData() {
    this.loadTransactions();
    this.loadBudgets();
    this.loadSummary();
  }

  loadTransactions() {
    this.financeService.getTransactions().subscribe(data => {
      this.transactions = data;
    });
  }

  loadBudgets() {
    this.financeService.getBudgets().subscribe(data => {
      this.budgets = data;
    });
  }

  loadSummary() {
    const today = new Date();
    this.financeService.getSummary(today.getFullYear(), today.getMonth() + 1).subscribe(data => {
      this.summary = data;
    });
  }

  addTransaction() {
    this.financeService.addTransaction(this.newTransaction).subscribe(() => {
      this.loadData();
      this.newTransaction.amount = 0;
      this.newTransaction.category = '';
    });
  }

  deleteTransaction(id: number) {
    this.financeService.deleteTransaction(id).subscribe(() => {
      this.loadTransactions();
      this.loadSummary();
    });
  }

  setBudget() {
    this.financeService.setBudget(this.newBudget).subscribe(() => {
      this.loadBudgets();
      this.newBudget.category = '';
      this.newBudget.monthlyLimit = 0;
    });
  }
}
