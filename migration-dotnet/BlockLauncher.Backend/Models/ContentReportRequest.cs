namespace BlockLauncher.Backend.Models;
public sealed record ContentReportRequest(string ProjectId,string? VersionId,string Reason,string Details);