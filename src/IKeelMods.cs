using System;
using System.Collections.Generic;

namespace SeaPowerKeel.Contract;

/// <summary>The mods and their code, as Keel knows them.</summary>
public interface IKeelMods
{
    /// <summary>Every plugin Keel found in the switched-on mods, started or not.</summary>
    IReadOnlyList<IKeelPlugin> Plugins { get; }

    /// <summary>Keel itself.</summary>
    IKeelPlugin Keel { get; }

    /// <summary>The folders of the mods that are switched on in the game's list, read from its settings file.</summary>
    IReadOnlyList<string> SwitchedOnFolders();

    /// <summary>The Workshop items the mod in this folder names as required in its <c>_info.ini</c>.</summary>
    IReadOnlyList<IRequiredItem> RequiredItems(string folder);

    /// <summary>Is this Workshop item another mod loader? Keel does its work, so a mod that names it needs nothing.</summary>
    bool IsOtherLoader(ulong workshopId);

    /// <summary>Do both paths name the same folder?</summary>
    bool SameFolder(string a, string b);

    /// <summary>A file in the mod's folder or one level below.</summary>
    IEnumerable<string> FindFile(string folder, string fileName);

    /// <summary>
    /// Keel's report puts a Sort button next to a load order warning while <paramref name="ready"/> says yes and the main menu is up; it
    /// calls <paramref name="open"/>.
    /// </summary>
    void OfferSort(Func<bool> ready, Action open);
}

/// <summary>What became of a plugin.</summary>
public enum PluginStatus
{
    /// <summary>Its turn to start is still to come.</summary>
    Pending,

    /// <summary>Started, no error so far.</summary>
    Running,

    /// <summary>Started, but it threw while starting or later.</summary>
    RunningWithErrors,

    /// <summary>Threw while starting.</summary>
    Failed,

    /// <summary>A rule kept it from starting: a missing dependency, a conflict, the wrong game version.</summary>
    NotStarted,

    /// <summary>Left out on purpose, and harmless: a second copy, or switched off.</summary>
    Skipped,

    /// <summary>Another mod loader starts it.</summary>
    LeftToAnchorChain,

    /// <summary>Started, and says itself that it does nothing for now.</summary>
    StandingDown,
}

/// <summary>One plugin of a mod.</summary>
public interface IKeelPlugin
{
    /// <summary>Its plugin id.</summary>
    string Id { get; }

    /// <summary>Ids of the same DLL's other entries: whoever asks for one of them means this plugin.</summary>
    IReadOnlyCollection<string> AlsoKnownAs { get; }

    /// <summary>Its name for players.</summary>
    string Name { get; }

    /// <summary>Its version.</summary>
    Version Version { get; }

    /// <summary>The DLL, with its path.</summary>
    string File { get; }

    /// <summary>The mod's folder, or null.</summary>
    string Folder { get; }

    /// <summary>The mod's Workshop item, 0 for a local mod.</summary>
    ulong WorkshopId { get; }

    /// <summary>What became of it.</summary>
    PluginStatus Status { get; }

    /// <summary>The word Keel's report has for <see cref="Status"/>.</summary>
    string StatusText { get; }

    /// <summary>Its code is started, with errors or not.</summary>
    bool IsRunning { get; }

    /// <summary>Its status is one the player should look at.</summary>
    bool IsProblem { get; }

    /// <summary>Why it did not start, or its first error; empty when there is nothing to say.</summary>
    string Reason { get; }

    /// <summary>The plugins its code asks for.</summary>
    IReadOnlyList<IPluginNeed> Needs { get; }

    /// <summary>Ids of the plugins that have to start after it.</summary>
    IReadOnlyCollection<string> LoadsBefore { get; }
}

/// <summary>A plugin another one asks for.</summary>
public interface IPluginNeed
{
    /// <summary>The plugin id asked for.</summary>
    string Id { get; }

    /// <summary>False: it only loads after that one when both are there.</summary>
    bool Required { get; }

    /// <summary>At least this version, or null.</summary>
    Version Min { get; }

    /// <summary>The versions it accepts in words ("1.1.0 or newer"), empty for any.</summary>
    string Range { get; }
}

/// <summary>A Workshop item a mod names as required.</summary>
public interface IRequiredItem
{
    /// <summary>The item.</summary>
    ulong WorkshopId { get; }

    /// <summary>The plugin in it.</summary>
    string PluginId { get; }

    /// <summary>Its name for players.</summary>
    string Name { get; }
}

/// <summary>The mod profiles a player saves in the game's Mods menu.</summary>
public interface IModProfiles
{
    /// <summary>The mods saved in a profile, in its order, installed or not; empty when there is no such profile.</summary>
    IReadOnlyList<IProfileMod> Mods(string profile);

    /// <summary>
    /// Gives a profile another name, in the game's settings and as the one the game starts with. The game's open Mods menu has to read its
    /// names again. Throws when it cannot be done.
    /// </summary>
    void Rename(string profile, string name);

    /// <summary>The choice "When the game starts" over these profiles; the names are read anew each time.</summary>
    IStartChoice AtStart(IEnumerable<string> profiles);
}

/// <summary>A mod in a profile.</summary>
public interface IProfileMod
{
    /// <summary>The name of its folder.</summary>
    string Folder { get; }

    /// <summary>Its Workshop item, 0 for a local mod.</summary>
    ulong WorkshopId { get; }

    /// <summary>The profile switches it on.</summary>
    bool On { get; }
}

/// <summary>What the game starts with: the mod list as it is, a question, or one profile.</summary>
public interface IStartChoice
{
    /// <summary>The lines to choose from.</summary>
    IList<string> Choices { get; }

    /// <summary>The line in use, -1 when its profile is gone.</summary>
    int Selected { get; }

    /// <summary>Uses this line from the next start on.</summary>
    void Choose(int line);
}
