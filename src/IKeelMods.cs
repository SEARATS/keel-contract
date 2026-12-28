using System.Collections.Generic;

namespace SeaPowerKeel.Contract;

/// <summary>The mods, as Keel knows them.</summary>
public interface IKeelMods
{
    /// <summary>The folders of the mods that are switched on in the game's list, read from its settings file.</summary>
    IReadOnlyList<string> SwitchedOnFolders();
}
