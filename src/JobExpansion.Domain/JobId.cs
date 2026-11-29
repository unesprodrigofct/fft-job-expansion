namespace JobExpansion.Domain;

public readonly record struct JobId(string PackageId, string Key)
{
    public override string ToString() => $"{PackageId}:{Key}";
}
