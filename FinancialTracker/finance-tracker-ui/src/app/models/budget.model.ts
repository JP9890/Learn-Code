export interface Budget {
    id?: number;
    category: string;
    monthlyLimit: number;
}

export interface ReportSummary {
    totalIncome: number;
    totalExpense: number;
    savings: number;
}
