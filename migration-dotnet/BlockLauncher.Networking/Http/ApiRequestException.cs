using System.Net;
namespace BlockLauncher.Networking.Http;
public sealed class ApiRequestException : HttpRequestException { public Uri RequestUri {get;} public ApiRequestException(Uri uri,string message,HttpStatusCode? status=null,Exception? inner=null):base(message,inner,status){RequestUri=uri;} }