using System;
using System.Collections.Generic;
using Godot;

namespace MelvorMods.Shared;

/// <summary>Find rows in a skill window without reading the skill again on every keystroke.</summary>
internal sealed class SkillListSearch
{
    // The window can be rebuilt for a resize, a different bait or another Thieving question. Only this
    // much survives it, never a node or a character's rates. A new character gets a new query.
    internal sealed class Query
    {
        string[] _words = [];
        internal string Text { get; private set; } = "";
        internal bool Active => _words.Length != 0;
        internal float ScrollBeforeSearch { get; private set; }

        internal bool Edit(string text, float scroll)
        {
            Text = text;
            string[] words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (words.AsSpan().SequenceEqual(_words)) return false;
            if (!Active) ScrollBeforeSearch = scroll;
            _words = words;
            return true;
        }

        // Use only the words the player can see. In particular, "???" must never match a hidden name.
        internal bool Matches(string name, string group)
        {
            foreach (string word in _words)
                if (!name.Contains(word, StringComparison.OrdinalIgnoreCase) &&
                    !group.Contains(word, StringComparison.OrdinalIgnoreCase)) return false;
            return true;
        }
    }

    readonly Query _query;
    readonly ScrollContainer _scroll;
    readonly Label _count, _empty;
    readonly string _noRows;
    Action? _draw;

    public Control Root { get; }

    public SkillListSearch(GameStyle style, Query query, string prompt, ScrollContainer scroll, Label empty, Action<Action> guard)
    {
        _query = query;
        _scroll = scroll;
        _empty = empty;
        _noRows = empty.Text;
        _empty.VerticalAlignment = VerticalAlignment.Center;
        Root = style.Spaced(new HBoxContainer(), 8);
        LineEdit box = style.SearchBox(prompt);
        box.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        box.TooltipText = "Type parts of a name in any order. Clear the search to return to your place.";
        box.Text = query.Text;
        box.TextChanged += text => guard(() =>
        {
            if (!query.Edit(text, scroll.ScrollVertical / style.Scale)) return;
            _draw?.Invoke();
            if (query.Active || query.ScrollBeforeSearch <= 0) scroll.ScrollVertical = 0;
            else
            {
                // Wait for the restored rows to be laid out. A short result list still clamps the bar to zero.
                SceneTree tree = scroll.GetTree();
                tree.ProcessFrame += Restore;
                void Restore()
                {
                    tree.ProcessFrame -= Restore;
                    if (!query.Active && GodotObject.IsInstanceValid(scroll) && scroll.IsInsideTree())
                        guard(() => scroll.SetDeferred(ScrollContainer.PropertyName.ScrollVertical, style.Px(query.ScrollBeforeSearch)));
                }
            }
        });
        Root.AddChild(box);

        _count = style.Text("", GameStyle.TextGrey, 12, GameStyle.SemiBold);
        _count.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        _count.MouseFilter = Control.MouseFilterEnum.Ignore;
        Root.AddChild(_count);
    }

    // Start from the last list the game and the window's other filters allowed. Keep that snapshot for
    // typing, including the rows the current search hides, so backspace can bring them back immediately.
    public void Show<T>(IReadOnlyList<T> all, Func<T, (string Name, string Group)> words,
        Action<IReadOnlyList<T>, IReadOnlyList<T>> draw, string? noRows = null)
    {
        _draw = () =>
        {
            IReadOnlyList<T> shown = all;
            if (_query.Active)
            {
                var matches = new List<T>();
                foreach (T row in all)
                {
                    var (name, group) = words(row);
                    if (_query.Matches(name, group)) matches.Add(row);
                }
                shown = matches;
            }
            draw(all, shown);

            _count.Visible = _query.Active;
            if (_query.Active)
            {
                string count = $"{shown.Count:N0} of {all.Count:N0}";
                if (_count.Text != count) _count.Text = count;
            }
            _scroll.Visible = shown.Count > 0;
            _empty.Visible = shown.Count == 0;
            if (_empty.Visible)
            {
                string message = all.Count == 0 ? noRows ?? _noRows : "No matches. Use the X in the search box to clear it.";
                if (_empty.Text != message) _empty.Text = message;
            }
        };
        _draw();
    }
}
