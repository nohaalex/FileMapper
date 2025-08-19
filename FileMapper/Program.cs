using FileMapper.Models;
using FileMapper.Services;

List<FieldConfig> sampleConfig = new()
{
    new FieldConfig
    {
        PropertyName = "Satzart",
        StartPosition = 0,
        Length = 1,
        Form = "A",
        Must = true,
        WithBlankLeft = true,
        WithBlankRight = false
    },
    new FieldConfig
    {
        PropertyName = "CustomerId",
        StartPosition = 1,
        Length = 5,
        Form = "N",
        Must = true,
        WithZeroLeft = true,
        WithZeroRight = false
    },
    new FieldConfig
    {
        PropertyName = "CustomerName",
        StartPosition = 6,
        Length = 20,
        Form = "A",
        Must = true,
        WithBlankLeft = false,
        WithBlankRight = true
    }
};

// Example fixed-length line (A + 00123 + John)
string sampleLine = "A00123Jason               ";

// Convert to dictionary
var parsedData = FixedLengthMapper.MapFromFixedLengthLine(sampleLine, sampleConfig);

Console.WriteLine("Parsed Data:");
foreach (var kv in parsedData)
    Console.WriteLine($"{kv.Key} = {kv.Value}");

// Convert back to fixed-length line
string rebuiltLine = FixedLengthMapper.MapToFixedLengthLine(parsedData, sampleConfig);
Console.WriteLine("\nRebuilt Line:");
Console.WriteLine($"'{rebuiltLine}'");
