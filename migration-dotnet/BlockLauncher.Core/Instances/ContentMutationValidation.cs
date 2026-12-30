namespace BlockLauncher.Core.Instances;

public static class ContentMutationValidation
{
    public static void Validate(ContentMutationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.InstanceId);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.RelativePath);
        var path = request.RelativePath.Replace('\\', '/');
        if (path.StartsWith('/') || Path.IsPathRooted(request.RelativePath) ||
            path.Split('/').Any(part => part is "" or "." or ".."))
            throw new InvalidDataException("Content path must be a normalized relative path.");

        var folder = path.Split('/')[0];
        if (folder is not ("mods" or "datapacks" or "resourcepacks" or "shaderpacks"))
            throw new InvalidDataException("Unsupported managed content folder.");

        if (request.Kind == ContentMutationKind.Install)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(request.StoredObjectId);
            ArgumentException.ThrowIfNullOrWhiteSpace(request.Sha1);
            if (request.Size is null or < 0) throw new ArgumentOutOfRangeException(nameof(request.Size));
            ArgumentException.ThrowIfNullOrWhiteSpace(request.ProjectType);
        }
        if (request.Kind == ContentMutationKind.Toggle && request.Enabled is null)
            throw new ArgumentException("Toggle requires a desired enabled state.", nameof(request));
    }
}
