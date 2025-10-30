using SmartUBK.Interfaces;
using SmartUBK.Models;
using System.Text;

namespace SmartUBK.Services
{
    public class CsvService : ICsvService
    {
        // ParseCsv can detect two formats:
        // - Format A: Standard CSV with multiple columns separated by commas (Excel shows multiple columns)
        // - Format B: Semicolon-grouped format with specific markers like "Released" or "Draft"
        public IEnumerable<UBKItemModel> ParseCsv(string csvContent, CsvMapping? mapping = null)
        {
            if (string.IsNullOrWhiteSpace(csvContent))
                yield break;

            using var reader = new System.IO.StringReader(csvContent);
            string? firstLine = reader.ReadLine();
            if (firstLine == null)
                yield break;

            // Detect format by counting top-level commas in the first line
            int commaCount = TopLevelFieldCount(firstLine) - 1; // subtract 1 to get comma count from field count
            
            // If comma count is greater than a threshold (e.g., 5), it's likely Format A (standard CSV)
            const int CommaThreshold = 15;
            bool isStandardCsv = commaCount >= CommaThreshold;

            if (!isStandardCsv)
            {
                // Try parse using semicolon grouped logic (Format B)
                foreach (var item in ParseCsvFromExcelSemicolonFormat(csvContent))
                    yield return item;
                yield break;
            }

            // Parse as standard CSV (Format A)
            // Reset reader to parse from beginning
            using var reader2 = new System.IO.StringReader(csvContent);
            
            // First line is the header (not valid data)
            string? headerLine = reader2.ReadLine();
            if (headerLine == null)
                yield break;

            var headers = SplitCsvLine(headerLine);

            // Parse data rows
            string? dataLine;
            while ((dataLine = reader2.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(dataLine))
                    continue;

                var values = SplitCsvLine(dataLine);
                var model = MapValuesToModel(values, headers, mapping);
                yield return model;
            }
        }

        // New: parse format similar to user's implementation using semicolons and splitting by Released/Draft markers
        private IEnumerable<UBKItemModel> ParseCsvFromExcelSemicolonFormat(string content)
        {
            // Remove escaped quotes and backslashes similar to user's ReadCsvFileAsString
            var cleaned = content.Replace("\"", "").Replace("\\", "");

            // Split by blocks, using pattern similar to user's Regex: (?<=Released\r\n|Draft\r\n)
            var blocks = System.Text.RegularExpressions.Regex.Split(cleaned, "(?<=Released\r\n|Draft\r\n)");

            // Each block contains multiple semicolon-separated values. Convert entire file into 2D array using semicolon as delimiter.
            var rows = ConvertTo2DArray(blocks, ';');

            // Map columns similarly to their transferToModelList mapping
            for (int i = 1; i < rows.GetLength(0); i++)
            {
                var model = new UBKItemModel();
                // Use safe access helper
                string Get(int r, int c) => (r >= 0 && r < rows.GetLength(0) && c >= 0 && c < rows.GetLength(1)) ? rows[r, c] : string.Empty;

                model.DomainName = Get(i, 0);
                model.ShortName = Get(i, 1);
                model.AbbreviationName = Get(i, 2);
                model.LongNameEnglish = Get(i, 3);
                model.LongNameGerman = Get(i, 4);
                model.EnglishDescription = Get(i, 5);
                model.GermanDescription = Get(i, 6);
                // map other fields as needed

                yield return model;
            }
        }

        private UBKItemModel MapValuesToModel(string[] values, string[] headers, CsvMapping? mapping)
        {
            var model = new UBKItemModel();

            if (mapping != null && mapping.ColumnIndex.Count > 0)
            {
                // mapping uses property names as keys
                void SetIfMapped(string propName, Action<string> setter)
                {
                    if (mapping.ColumnIndex.TryGetValue(propName, out var idx) && idx >= 0 && idx < values.Length)
                        setter(values[idx].Trim());
                }

                SetIfMapped("AbbreviationName", v => model.AbbreviationName = v);
                SetIfMapped("ShortName", v => model.ShortName = v);
                SetIfMapped("LongNameEnglish", v => model.LongNameEnglish = v);
                SetIfMapped("LongNameGerman", v => model.LongNameGerman = v);
                SetIfMapped("EnglishDescription", v => model.EnglishDescription = v);
                SetIfMapped("GermanDescription", v => model.GermanDescription = v);
                SetIfMapped("DomainName", v => model.DomainName = v);
                SetIfMapped("Category", v => model.Category = v);
                SetIfMapped("Classification", v => model.Classification = v);
                SetIfMapped("CreatedBy", v => model.CreatedBy = v);
                SetIfMapped("LifecycleStage", v => model.LifecycleStage = v);
                SetIfMapped("CreationDate", v => model.CreationDate = v);
                SetIfMapped("LastModifiedDate", v => model.LastModifiedDate = v);
            }
            else
            {
                // Use header names to map automatically (header -> known field names)
                for (int i = 0; i < headers.Length && i < values.Length; i++)
                {
                    var h = headers[i].Trim();
                    var v = values[i].Trim();
                    switch (h.ToLowerInvariant())
                    {
                        case "abbreviation name":
                        case "abbreviationname": 
                            model.AbbreviationName = v; 
                            break;
                        case "short name":
                        case "shortname": 
                            model.ShortName = v; 
                            break;
                        case "long name en":
                        case "longnameenglish": 
                            model.LongNameEnglish = v; 
                            break;
                        case "long name de":
                        case "longnamegerman": 
                            model.LongNameGerman = v; 
                            break;
                        case "description en":
                        case "englishdescription": 
                            model.EnglishDescription = v; 
                            break;
                        case "description de":
                        case "germandescription": 
                            model.GermanDescription = v; 
                            break;
                        case "domain name":
                        case "domainname": 
                            model.DomainName = v; 
                            break;
                        case "rb classifications":
                        case "category": 
                            model.Category = v; 
                            break;
                        case "autosar classifications":
                        case "classification": 
                            model.Classification = v; 
                            break;
                        case "created by":
                        case "createdby": 
                            model.CreatedBy = v; 
                            break;
                        case "life cycle state":
                        case "lifecyclestage": 
                            model.LifecycleStage = v; 
                            break;
                        case "created on":
                        case "creationdate": 
                            model.CreationDate = v; 
                            break;
                        case "updated on":
                        case "lastmodifieddate": 
                            model.LastModifiedDate = v; 
                            break;
                        default: break;
                    }
                }
            }

            return model;
        }

        private int TopLevelFieldCount(string line)
        {
            // Count top-level commas not inside quotes
            bool inQuotes = false;
            int fields = 1;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        i++; // escaped quote
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    fields++;
                }
            }
            return fields;
        }

        private string[,] ConvertTo2DArray(string[] inputArray, char delimiter)
        {
            if (inputArray == null || inputArray.Length == 0)
            {
                return new string[0,0];
            }

            List<string[]> tempList = new List<string[]>();

            foreach (var item in inputArray)
            {
                if (!string.IsNullOrWhiteSpace(item))
                {
                    string[] splitArray = item.Split(delimiter);
                    tempList.Add(splitArray);
                }
            }

            int numRows = tempList.Count;
            int numCols = tempList.Count > 0 ? tempList[0].Length : 0;

            string[,] resultArray = new string[numRows, numCols];

            for (int i = 0; i < numRows; i++)
            {
                for (int j = 0; j < numCols; j++)
                {
                    resultArray[i, j] = tempList[i][j];
                }
            }

            return resultArray;
        }

        private string[] SplitCsvLine(string line)
        {
            var values = new List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        sb.Append('"');
                        i++; // skip escaped quote
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    values.Add(sb.ToString());
                    sb.Clear();
                }
                else
                {
                    sb.Append(c);
                }
            }
            values.Add(sb.ToString());
            return values.ToArray();
        }
    }
}
