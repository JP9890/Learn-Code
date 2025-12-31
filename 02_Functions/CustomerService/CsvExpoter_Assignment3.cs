using System.Collections.Generic;
using System.Text;

public class CsvExporter
{
    public string ExportCustomersToCSV(List<Customer> customers)
    {
        if (customers == null) return string.Empty;

        StringBuilder sb = new StringBuilder();

        sb.AppendLine("ID,Company,Contact,Country");

        foreach (var item in customers)
        {
            sb.AppendLine($"{item.CustomerID},{item.CompanyName},{item.ContactName},{item.Country}");
        }

        return sb.ToString();
    }
}