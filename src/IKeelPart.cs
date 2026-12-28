using System;

namespace SeaPowerKeel.Contract;

/// <summary>
/// A part of Keel: a DLL in Keel's folder with a manifest next to it (<c>MyPart.part.ini</c>). The class the manifest names implements this
/// and has a constructor without parameters. Parts implement this interface, so it never changes.
/// </summary>
public interface IKeelPart
{
    /// <summary>The same id as in the manifest.</summary>
    string Id { get; }

    /// <summary>The same version as in the manifest.</summary>
    Version Version { get; }

    /// <summary>
    /// Called once on the game's main thread, at the moment the manifest names. When it throws, the part counts as failed and the report
    /// says why; Keel and the other parts go on.
    /// </summary>
    void Start(IKeelHost host);
}
