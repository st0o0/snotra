using Snotra.Models;

namespace Snotra.Sources;

/// <summary>Creates the sources of one kind. Registered explicitly in DI, one registration per kind.</summary>
public interface IDocSourceKind
{
    SourceKind Kind { get; }

    IDocSource Create(SourceDefinition source);
}
