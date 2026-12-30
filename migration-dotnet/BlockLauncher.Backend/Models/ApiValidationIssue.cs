namespace BlockLauncher.Backend.Models;
public sealed record ApiValidationIssue(string Field,string Code,string Message);