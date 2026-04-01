export interface Transaction {
    id: number;
    type: 'Income' | 'Expense';
    amount: number;
    category: string;
    date: Date;
}

export interface AddTransactionRequest {
    type: 'Income' | 'Expense';
    amount: number;
    category: string;
    date: Date;
}
