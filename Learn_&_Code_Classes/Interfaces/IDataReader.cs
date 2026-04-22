using System.Collections.Generic;
using CleanCodeAssignments.Comprehensive.Models;

namespace CleanCodeAssignments.Comprehensive.Interfaces;

public interface IDataReader
{
    IEnumerable<string> ReadRawData(string filePath);
    IEnumerable<DataRecord> ParseData(IEnumerable<string> rawData, ProcessingResult result);
}
