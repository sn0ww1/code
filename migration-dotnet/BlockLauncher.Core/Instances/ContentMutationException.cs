namespace BlockLauncher.Core.Instances;

public sealed class ContentMutationException : Exception
{
    public ContentMutationException(string message) : base(message) { }
    public ContentMutationException(string message, Exception innerException) : base(message, innerException) { }
}
