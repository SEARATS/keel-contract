using System;
using System.Collections.Generic;

namespace SeaPowerKeel.Contract;

/// <summary>
/// What Keel lends a part. Only Keel implements this and the interfaces it leads to, so they can grow; nothing in them is ever changed or
/// taken away.
/// </summary>
public interface IKeelHost
{
    /// <summary>The version of the contract this Keel was built with.</summary>
    Version Contract { get; }

    /// <summary>Keel's log, with the lines of every part.</summary>
    IKeelLog Log { get; }

    /// <summary>What the game is doing.</summary>
    IGameState Game { get; }

    /// <summary>Keel's config file.</summary>
    IKeelSettings Settings { get; }

    /// <summary>The mods and their code.</summary>
    IKeelMods Mods { get; }

    /// <summary>The mod profiles saved in the game.</summary>
    IModProfiles Profiles { get; }

    /// <summary>Steam's Workshop.</summary>
    IWorkshop Workshop { get; }

    /// <summary>Adds a section to Keel's report. Asked each time the report is written.</summary>
    void AddReport(Func<string> section);

    /// <summary>Adds rows at the end of Keel's Options tab. Called each time the game's Options page opens.</summary>
    void AddOptions(Action<IOptionsRows> rows);

    /// <summary>Adds rows under one of the headings Keel's Options tab has itself, such as "Mods menu".</summary>
    void AddOptions(string heading, Action<IOptionsRows> rows);

    /// <summary>Calls this every frame. When it throws, it is called no more and the log says why.</summary>
    void EveryFrame(Action update);

    /// <summary>
    /// Notes what the part is doing before native code can crash the game: the crash report then names it. Dispose it when that is done.
    /// </summary>
    IDisposable Activity(string what);

    /// <summary>Reads an author's update notes, Markdown or BBCode, line by line.</summary>
    IReadOnlyList<INoteLine> ReadNotes(IEnumerable<string> lines);

    /// <summary>One line of such a text without its marks.</summary>
    string CleanNote(string line);
}

/// <summary>Keel's log.</summary>
public interface IKeelLog
{
    /// <summary>Something worth knowing.</summary>
    void Info(string text);

    /// <summary>Something that does not work, while the rest goes on.</summary>
    void Warn(string text);

    /// <summary>Something that failed.</summary>
    void Error(string text);
}

/// <summary>What the game is doing.</summary>
public interface IGameState
{
    /// <summary>A mission is running.</summary>
    bool InMission { get; }

    /// <summary>The game's menus exist, so its UI can be used.</summary>
    bool MenuUp { get; }

    /// <summary>Opens the Mods menu as its button on the main menu does. Throws when the main menu is not there.</summary>
    void OpenModsMenu();
}

/// <summary>Keel's config file. A setting shows in it from the moment it is asked for.</summary>
public interface IKeelSettings
{
    /// <summary>A switch.</summary>
    IKeelSetting<bool> Switch(string section, string key, bool standard, string description);

    /// <summary>A number.</summary>
    IKeelSetting<float> Number(string section, string key, float standard, string description);

    /// <summary>A text.</summary>
    IKeelSetting<string> Text(string section, string key, string standard, string description);
}

/// <summary>One setting; a new value is written to the file at once.</summary>
public interface IKeelSetting<T>
{
    /// <summary>The value in use.</summary>
    T Value { get; set; }
}

/// <summary>Adds rows to Keel's Options tab, in the game's own style.</summary>
public interface IOptionsRows
{
    /// <summary>A heading.</summary>
    void Header(string text);

    /// <summary>A line of text.</summary>
    void Note(string text);

    /// <summary>A check box.</summary>
    void Check(string label, bool value, Action<bool> changed, string tip);

    /// <summary>A list to choose one line from; <paramref name="selected"/> -1 shows none as chosen.</summary>
    void Choice(string label, IList<string> values, int selected, Action<int> changed, string tip);

    /// <summary>A slider in steps of <paramref name="step"/>, its value shown through <paramref name="format"/>.</summary>
    void Slider(string label, float value, float min, float max, float step, Action<float> changed, Func<float, string> format, string tip);
}

/// <summary>What a line of update notes is.</summary>
public enum NoteLineKind
{
    /// <summary>The version the lines below belong to.</summary>
    Version,

    /// <summary>A heading.</summary>
    Heading,

    /// <summary>A point of a list.</summary>
    Bullet,

    /// <summary>Plain text.</summary>
    Plain,
}

/// <summary>One line of an author's update notes.</summary>
public interface INoteLine
{
    /// <summary>What it is.</summary>
    NoteLineKind Kind { get; }

    /// <summary>A bullet under a bullet is 1, and so on.</summary>
    int Level { get; }

    /// <summary>The text without marks.</summary>
    string Text { get; }

    /// <summary>The text cut to about <paramref name="max"/> characters, at a word.</summary>
    string Short(int max);
}
