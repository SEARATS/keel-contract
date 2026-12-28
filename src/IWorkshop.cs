using System;
using System.Collections.Generic;

namespace SeaPowerKeel.Contract;

/// <summary>
/// Steam's Workshop: items through the game's own connection, and Steam's public pages. The calls that read a page wait for Steam and
/// throw when it does not answer: never on the game's thread.
/// </summary>
public interface IWorkshop
{
    /// <summary>
    /// Subscribes to an item and gets its newest version. Only after a click of the player. <paramref name="tooOld"/> is the plugin of it
    /// that is here already in a version too old, else null.
    /// </summary>
    IWorkshopDownload Get(ulong id, string name, IKeelPlugin tooOld);

    /// <summary>The item's download in this game, whoever started it, or null.</summary>
    IWorkshopDownload Download(ulong id);

    /// <summary>Goes up whenever a download has news.</summary>
    int News { get; }

    /// <summary>The items that arrived and that nobody has put into the open mod list yet (<see cref="IWorkshopDownload.Placed"/>).</summary>
    IReadOnlyList<IWorkshopDownload> Arrived();

    /// <summary>Where Steam has put an item, or null.</summary>
    string FolderOf(ulong id);

    /// <summary>The address of an item's page.</summary>
    string PageUrl(ulong id);

    /// <summary>The updates on an item's changelog page, newest first; empty when Steam gives none.</summary>
    IReadOnlyList<IWorkshopUpdate> Updates(ulong id);

    /// <summary>A page or file of Steam's; with <paramref name="form"/> the request posts it.</summary>
    byte[] Read(string url, string form);

    /// <summary>Is this the address of a picture on Steam's own servers? No other picture may be loaded.</summary>
    bool IsPicture(string url);

    /// <summary>A picture's address that makes Steam send it in about this size.</summary>
    string Sized(string url, int width, int height);
}

/// <summary>A Workshop item on its way.</summary>
public interface IWorkshopDownload
{
    /// <summary>The item.</summary>
    ulong Id { get; }

    /// <summary>It is still coming.</summary>
    bool Running { get; }

    /// <summary>Why it did not come, or null.</summary>
    string Problem { get; }

    /// <summary>How far it is, in words.</summary>
    string Text { get; }

    /// <summary>It is in the open mod list now.</summary>
    void Placed();
}

/// <summary>One update of a Workshop item.</summary>
public interface IWorkshopUpdate
{
    /// <summary>When, in UTC.</summary>
    DateTime Time { get; }

    /// <summary>What its author wrote.</summary>
    string Text { get; }
}
