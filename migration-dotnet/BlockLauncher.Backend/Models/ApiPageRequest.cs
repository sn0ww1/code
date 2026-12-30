namespace BlockLauncher.Backend.Models;
public sealed record ApiPageRequest(int Offset=0,int Limit=20){public ApiPageRequest Normalize(int max=100)=>new(Math.Max(0,Offset),Math.Clamp(Limit,1,max));}