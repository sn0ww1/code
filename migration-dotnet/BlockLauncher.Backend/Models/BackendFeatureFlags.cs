namespace BlockLauncher.Backend.Models;
public sealed record BackendFeatureFlags(bool InstanceSharing,bool ContentSync,bool NewsFeed,bool AutomaticUpdates);