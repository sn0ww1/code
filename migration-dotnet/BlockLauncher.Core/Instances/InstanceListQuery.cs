namespace BlockLauncher.Core.Instances;
public sealed record InstanceListQuery(InstanceFilter? Filter,InstanceSortMode SortMode,bool Descending,int Offset,int Limit);