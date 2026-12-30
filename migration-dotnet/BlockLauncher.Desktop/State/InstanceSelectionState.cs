namespace BlockLauncher.Desktop.State;
public sealed record InstanceSelectionState(IReadOnlySet<string> SelectedIds)
{
 public InstanceSelectionState Toggle(string id)
 {
  ArgumentException.ThrowIfNullOrWhiteSpace(id);
  var next=new HashSet<string>(SelectedIds,StringComparer.Ordinal);
  if(!next.Add(id)) next.Remove(id);
  return new InstanceSelectionState(next);
 }
}