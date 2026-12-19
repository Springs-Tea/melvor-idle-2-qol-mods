using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using GamesByMalcs.Melvor2;
using GamesByMalcs.Melvor2.Components.ArtisanAction;
using GamesByMalcs.Melvor2.Components.CraftingAction;
using GamesByMalcs.Melvor2.Components.Experience;
using GamesByMalcs.Melvor2.Entities;
using GamesByMalcs.Melvor2.Entities.Bank;
using GamesByMalcs.Melvor2.Entities.Cooking;
using GamesByMalcs.Melvor2.Entities.Firemaking;
using GamesByMalcs.Melvor2.Entities.Herblore;
using GamesByMalcs.Melvor2.Localization;
using GamesByMalcs.Melvor2.Tooltips;
using Godot;
using MelvorModLoader;
using MelvorMods.Shared;

namespace RecipeRates;

/// <summary>
/// Shows what a recipe gives per hour before you make it: the XP per hour under the "+13" of every recipe in
/// a skill's list (the best one in gold), and in that tag's tooltip the full hour: XP, items made, items
/// used, what the products sell for and how long the materials in the bank last.
/// Works for every skill that makes things from a recipe list: Smithing, Crafting, Fletching, Runecrafting,
/// Beastcrafting, Cooking, Firemaking and Herblore.
/// </summary>
public class RecipeRatesMod : IMod
{
    const string LabelName = "RecipeRatesLabel";
    // Keep the blank line in our own entry so a reused XP tag can drop the whole block at once.
    static readonly string Marker = "\n\n" + UiText.Get("[color=#b5b5b5]Per hour (estimate)") + "[/color]";
    // The game's own colours for gains, losses and highlighted words in its tooltips and footer.
    const string Gain = "green", Loss = "#ff4500", Quiet = "#b5b5b5";
    static readonly string Highlight = "#" + GameStyle.Highlight.ToHtml(false);

    // The game's "+13" tag keeps the XP stats it shows, and its tooltip, to itself.
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Experience")]
    static extern ExperienceStats? ExperienceOf(SkillXPPanel panel);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_XPTooltip")]
    static extern TextTooltip? TooltipOf(SkillXPPanel panel);
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_contentText")]
    static extern ref List<(string? Message, ILocalizedString? Localized)> ContentOf(TextTooltip tooltip);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "UpdateContent")]
    static extern void Redraw(TextTooltip tooltip);

    ModContext _ctx = null!;
    readonly GameStyle _style = new();
    Game? _game;
    BankEntity? _bank;
    // Which recipe a "+13" tag belongs to: the tag shows the recipe's own XP stats object.
    readonly Dictionary<ExperienceStats, IActiveCraftingRecipe> _recipes = new(ReferenceEqualityComparer.Instance);
    readonly List<SkillXPPanel> _panels = new();
    readonly List<(SkillXPPanel Panel, Rates Rates, bool InList)> _shown = new();
    readonly Tempo _tick = new(500);
    bool _stopped, _tooltips = true, _firstLogged;

    public void OnLoad(ModContext ctx)
    {
        _ctx = ctx;
        ctx.Frame += OnFrame;
        ctx.Log("Ready.");
    }

    void OnFrame()
    {
        if (_stopped || !_tick.Due()) return;   // twice a second
        Game? game = GameAccess.CurrentGame;
        // On the main menu nothing of the character that was open is kept.
        if (game is not { IsSaveLoaded: true }) { _game = null; _bank = null; _recipes.Clear(); _panels.Clear(); _shown.Clear(); return; }
        try
        {
            if (!ReferenceEquals(game, _game)) { _game = game; MapRecipes(game); }
            Update();
        }
        catch (Exception e)
        {
            // A private member that is gone after a game update ends up here.
            _ctx.Log("Stopped (the game was updated?): " + e);
            _stopped = true;
        }
    }

    void MapRecipes(Game game)
    {
        _recipes.Clear();
        _bank = game.Entities.TryGetObjectById("MelvorBase:Bank", out GameEntity? bank) ? bank as BankEntity : null;
        foreach (var entity in game.Entities.GetAllObjects())
            foreach (var component in entity.Components.Values)
            {
                IEnumerable<IActiveCraftingRecipe>? recipes = component switch
                {
                    ArtisanActionComponent a => a.ActiveRecipes.Values,
                    HerbloreActionComponent h => h.ActiveRecipes.Values,
                    CookingActionComponent c => c.ActiveRecipes.Values,
                    FiremakingActionComponent f => f.ActiveRecipes.Values,
                    _ => null,
                };
                if (recipes == null) continue;
                foreach (IActiveCraftingRecipe recipe in recipes)
                    _recipes[recipe.Stats.Experience] = recipe;
            }
        _ctx.Log($"Character opened: {_recipes.Count} recipes known.");
    }

    void Update()
    {
        _panels.Clear();
        _shown.Clear();
        if (GameAccess.FindGameView() is { } view) Collect(view, _panels);

        foreach (SkillXPPanel panel in _panels)
        {
            ExperienceStats? xp = ExperienceOf(panel);
            if (xp == null || !_recipes.TryGetValue(xp, out IActiveCraftingRecipe? recipe) || Rates.For(recipe) is not { } rates)
            {
                // A reused tag that now shows something else.
                if (panel.FindChild(LabelName, true, false) is Control stale) stale.Visible = false;
                if (_tooltips) ShowInTooltip(panel, null, false);
                continue;
            }
            _shown.Add((panel, rates, InRecipeList(panel)));
        }

        // The recipe with the most XP per hour among those listed stands out, when there is a choice.
        double best = 0;
        int listed = 0;
        foreach (var (_, rates, inList) in _shown)
            if (inList) { listed++; best = Math.Max(best, rates.XpPerHour); }

        foreach (var (panel, rates, inList) in _shown)
        {
            bool isBest = inList && listed > 1 && best > 0 && rates.XpPerHour >= best - 0.5;
            if (inList) ShowInList(panel, rates, isBest);
            if (_tooltips) ShowInTooltip(panel, rates, isBest);
        }

        if (!_firstLogged && _shown.Count > 0)
        {
            _firstLogged = true;
            _ctx.Log($"Rates shown on {_shown.Count} recipes ({listed} in a list).");
        }
#if DEVTOOLS
        DevCapture();
#endif
    }

    // Only what is on screen: a hidden page costs nothing.
    static void Collect(Node node, List<SkillXPPanel> panels)
    {
        if (node is CanvasItem { Visible: false }) return;
        if (node is SkillXPPanel panel) { panels.Add(panel); return; }
        for (int i = 0, n = node.GetChildCount(); i < n; i++) Collect(node.GetChild(i), panels);
    }

    static CraftingRecipeButton? RecipeButtonOf(Node node)
    {
        for (Node? n = node.GetParent(); n != null; n = n.GetParent())
            if (n is CraftingRecipeButton button) return button;
        return null;
    }

    static bool InRecipeList(Node node) => RecipeButtonOf(node) != null;

    // ---- the list: "5,760 /hr" right under the game's "+8" tag --------------------------------------------

    void ShowInList(SkillXPPanel panel, Rates rates, bool isBest)
    {
        // Our line hangs on the tag's own label: a label does not arrange its children, so nothing in the
        // game's layout moves.
        if (panel.FindChild("SkillXPLabel", true, false) is not Label anchor) return;
        var line = anchor.GetNodeOrNull<HBoxContainer>(LabelName);
        if (line == null)
        {
            // A step smaller than the game's own number, so it reads as its footnote at any UI size.
            int size = anchor.LabelSettings?.FontSize ?? anchor.GetThemeFontSize("font_size");
            line = _style.Spaced(new HBoxContainer { Name = LabelName, MouseFilter = Control.MouseFilterEnum.Ignore }, 2);
            Label number = _style.Text("", GameStyle.TextPaper, Math.Max(10, size - 2), GameStyle.SemiBold);
            number.Name = "Number";
            number.MouseFilter = Control.MouseFilterEnum.Ignore;
            Label unit = _style.Text(UiText.Get("/hr"), GameStyle.TextDim, Math.Max(9, size - 3));
            unit.Name = "Unit";
            unit.MouseFilter = Control.MouseFilterEnum.Ignore;
            line.AddChild(number);
            line.AddChild(unit);
            anchor.AddChild(line);
        }
        Label value = line.GetNode<Label>("Number"), suffix = line.GetNode<Label>("Unit");
        value.AddThemeColorOverride("font_color", isBest ? GameStyle.Highlight : GameStyle.TextPaper);
        line.Visible = true;

        // The space under the tag is free unless the recipe has a long row of ingredients: then fall back
        // to shorter forms rather than write over the last one.
        float right = panel.GlobalPosition.X + panel.Size.X - 2, top = panel.GlobalPosition.Y + panel.Size.Y + 1;
        float taken = IngredientsEnd(panel, top);
        (string Number, bool Unit)[] forms =
        {
            (Rates.Number(rates.XpPerHour), true),
            (Rates.Compact(rates.XpPerHour), true),
            (Rates.Compact(rates.XpPerHour), false),
        };
        foreach (var (number, unit) in forms)
        {
            if (value.Text != number) value.Text = number;
            suffix.Visible = unit;
            line.Size = line.GetCombinedMinimumSize();
            if (right - line.Size.X >= taken + 4) break;
        }
        line.GlobalPosition = new Vector2(MathF.Round(right - line.Size.X), MathF.Round(top));
    }

    // Where the ingredient icons that share our line's height end, or far left when there are none.
    static float IngredientsEnd(SkillXPPanel panel, float top)
    {
        float end = float.MinValue;
        if (RecipeButtonOf(panel)?.FindChild("RecipeCostContainer", true, false) is not Control costs) return end;
        for (int i = 0, n = costs.GetChildCount(); i < n; i++)
        {
            if (costs.GetChild(i) is not Control { Visible: true } icon) continue;
            if (icon.GlobalPosition.Y > top + 14 || icon.GlobalPosition.Y + icon.Size.Y < top) continue;   // another row
            end = Math.Max(end, icon.GlobalPosition.X + icon.Size.X);
        }
        return end;
    }

    // ---- the tooltip: the whole hour ----------------------------------------------------------------------

    // Since 0.11.9 a tooltip entry can hold a translation instead of a plain message. Only our own
    // plain entry belongs to us. Leave the game's localized lines intact when its XP or our rates change.
    static bool IsHourly((string? Message, ILocalizedString? Localized) line) =>
        line.Localized == null && line.Message?.StartsWith(Marker, StringComparison.Ordinal) == true;

    void ShowInTooltip(SkillXPPanel panel, Rates? rates, bool isBest)
    {
        try
        {
            if (TooltipOf(panel) is not { } tooltip) return;
            var content = ContentOf(tooltip);
            int at = content.FindIndex(IsHourly);
            if (rates == null)
            {
                if (at < 0) return;
                content.RemoveAt(at);
                Redraw(tooltip);
                return;
            }
            string block = TooltipBlock(rates, isBest);
            if (at < 0) tooltip.AppendContent(block);
            else if (content[at].Message != block)
            {
                content[at] = (block, null);
                Redraw(tooltip);
            }
        }
        catch (Exception e) when (e is MissingMethodException or MissingFieldException)
        {
            _tooltips = false;
            _ctx.Log("The XP tooltip changed in this game version: the hourly breakdown is left out. " + e.Message);
        }
    }

    string TooltipBlock(Rates rates, bool isBest)
    {
        double perHour = rates.RewardsPerHour;
        var sb = new StringBuilder(Marker);
        sb.Append(UiText.Format($"\nSkill XP: [color={Gain}]{Rates.Number(rates.XpPerHour)}[/color]"));
        foreach (Rates.Line made in rates.Made)
        {
            sb.Append('\n').Append(made.Name);
            if (made.BurnChance is { } chance) sb.Append(UiText.Format($" ({chance:P2})"));
            sb.Append($": [color={Gain}]+{Rates.Number(made.PerReward * perHour)}[/color]");
        }
        foreach (Rates.Line used in rates.Used)
            sb.Append($"\n{used.Name}: [color={Loss}]{Rates.Number(used.PerReward * perHour)}[/color]");
        if (rates.SellValuePerHour >= 1)
            sb.Append(UiText.Format($"\nSell value: [color={Highlight}]{Rates.Number(rates.SellValuePerHour)} {rates.SellCurrency}[/color]"));

        sb.Append(UiText.Format($"\n\n[color={Quiet}]One every {rates.SecondsPerReward:0.##}s"));
        if (rates.Success < 0.9995) sb.Append(UiText.Format($", {rates.Success:P0} success"));
        sb.Append("[/color]");

        // Whole minutes: the bank changes with every item made, and a line that ticks would redraw the
        // tooltip all the time.
        if (_bank != null && rates.MaterialLimit(_bank) is { } limit && double.IsFinite(limit.Attempts))
        {
            double seconds = limit.Attempts * rates.SecondsPerReward;
            sb.Append(seconds <= 0 ? UiText.Format($"\n[color={Loss}]Not enough materials[/color]")
                    : seconds < 60 ? UiText.Format($"\n[color={Quiet}]Materials for less than a minute[/color]")
                    : UiText.Format($"\n[color={Quiet}]Materials for {Whole(seconds)}[/color]"));
            // Show changing stock only for a shortfall. While the recipe runs its full cost stays put.
            string name = limit.Cost.Item?.DisplayName.GetPluralText(1) ?? limit.Cost.Name;
            long needed = limit.Cost.Needed;
            string detail = limit.Have < needed
                ? UiText.Format($"{name}: {limit.Have:N0}/{needed:N0} · {needed - limit.Have:N0} missing")
                : UiText.Format($"First to run out: {name} ({needed:N0} per attempt)");
            sb.Append($"\n[color={Quiet}]{detail}[/color]");
            string level = rates.LevelEstimate(limit.Attempts);
            if (level.Length > 0) sb.Append($"\n[color={Highlight}]{level}[/color]");
        }
        if (isBest) sb.Append(UiText.Format($"\n[color={Highlight}]Most XP per hour in this list[/color]"));
        return sb.ToString();
    }

    static string Whole(double seconds)
    {
        if (seconds >= 100 * 3600) return UiText.Format($"{seconds / 3600:N0}h");
        var t = TimeSpan.FromSeconds(seconds);
        return t.TotalHours >= 1 ? UiText.Format($"{(int)t.TotalHours}h {t.Minutes}m") : UiText.Format($"{t.Minutes}m");
    }

#if DEVTOOLS
    // Development: each time a recipe list comes on screen, and each time one of the XP tooltips is opened,
    // save a picture of the game into the mod's folder; log what was worked out the first time.
    int _listScans, _tipScans;
    bool _logged;

    void DevCapture()
    {
        _listScans = _shown.Any(s => s.InList) ? _listScans + 1 : 0;
        if (_listScans == 3)
        {
            Save("shot-list.png");
            if (!_logged)
            {
                _logged = true;
                foreach (var (panel, rates, inList) in _shown.Take(10))
                    _ctx.Log($"Dev: {(inList ? "list" : "other")} {rates.XpPerHour:N0} XP/hr, {rates.SecondsPerReward:0.###}s each, sell {rates.SellValuePerHour:N0}, " +
                             string.Join(", ", rates.Made.Concat(rates.Used).Select(i => $"{i.Name} {i.PerReward * rates.RewardsPerHour:+0.#;-0.#}")));
            }
        }
        if (!_tooltips) return;
        var current = _shown.FirstOrDefault(s => TooltipOf(s.Panel) is { IsShown: true });
        _tipScans = current.Panel != null ? _tipScans + 1 : 0;
        if (_tipScans == 2 && current.Panel != null && TooltipOf(current.Panel) is { } tip)
        {
            var lines = ContentOf(tip);
            string heading = Marker.Trim().Replace("[color=#b5b5b5]", "").Replace("[/color]", "");
            bool rendered = tip.FindChildren("*", "RichTextLabel", true, false).OfType<RichTextLabel>()
                .Any(label => label.IsVisibleInTree() && label.GetParsedText().Contains(heading, StringComparison.Ordinal));
            _ctx.Log($"Dev: XP tooltip ({(current.InList ? "list" : "selected")}): {lines.Count(IsHourly)} hourly block(s), " +
                     $"heading visible={rendered}, {current.Rates.XpPerHour:N0} XP/hr.");
            Save("shot-tooltip.png");
        }
    }

    void Save(string file)
    {
        _ctx.Tree.Root.GetTexture().GetImage().SavePng(System.IO.Path.Combine(_ctx.Directory, file));
        _ctx.Log("Dev: saved " + file);
    }
#endif
}
