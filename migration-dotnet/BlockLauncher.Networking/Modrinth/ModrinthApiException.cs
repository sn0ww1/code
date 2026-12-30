using System.Net;
namespace BlockLauncher.Networking.Modrinth;
public sealed class ModrinthApiException : HttpRequestException { public ModrinthApiException(string message,HttpStatusCode? status=null):base(message,null,status){} }