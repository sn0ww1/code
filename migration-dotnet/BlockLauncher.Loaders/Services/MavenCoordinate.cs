namespace BlockLauncher.Loaders.Services;
public sealed record MavenCoordinate(string Group,string Artifact,string Version,string? Classifier,string Extension)
{
 public static MavenCoordinate Parse(string value)
 {
  ArgumentException.ThrowIfNullOrWhiteSpace(value);
  var extSplit=value.Split('@',2); var extension=extSplit.Length==2?extSplit[1]:"jar";
  var parts=extSplit[0].Split(':');
  if(parts.Length is <3 or >4) throw new FormatException("Maven coordinate must be group:artifact:version[:classifier][@extension].");
  if(parts.Any(string.IsNullOrWhiteSpace)) throw new FormatException("Maven coordinate contains an empty segment.");
  return new(parts[0],parts[1],parts[2],parts.Length==4?parts[3]:null,extension);
 }
 public string RelativePath => string.Join('/',Group.Split('.').Append(Artifact).Append(Version).Append(Artifact+"-"+Version+(Classifier is null?"":"-"+Classifier)+"."+Extension));
}