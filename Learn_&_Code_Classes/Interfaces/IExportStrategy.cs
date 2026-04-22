using System.Collections.Generic;
using CleanCodeAssignments.Comprehensive.Models;

namespace CleanCodeAssignments.Comprehensive.Interfaces;

public interface IExportStrategy
{
    string FormatName { get; }
    void Export(IEnumerable<DataRecord> records, string filePath);
}
