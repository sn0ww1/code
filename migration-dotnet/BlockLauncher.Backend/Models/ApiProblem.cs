namespace BlockLauncher.Backend.Models;
public sealed record ApiProblem(string Type,string Title,int Status,string? Detail,string? Instance);