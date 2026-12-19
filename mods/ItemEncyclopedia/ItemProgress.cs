using System;
using System.Collections.Generic;
using System.Linq;
using GamesByMalcs.Melvor2;
using GamesByMalcs.Melvor2.Components.Shop;
using GamesByMalcs.Melvor2.Data.Items;
using GamesByMalcs.Melvor2.Data.Recipes;
using GamesByMalcs.Melvor2.Entities.Quests;
using GamesByMalcs.Melvor2.Entities.Shop;

namespace ItemEncyclopedia;

/// <summary>The character's shop purchases and quest hand-ins that use one item.</summary>
sealed class ItemProgress
{
    public readonly record struct Counts(long Bought, long Limit, long ShopCost, int Completed, int Quests,
        long QuestCost, long Shortfall);

    readonly List<(ShopComponent Shop, ShopPurchase Purchase, long Cost)> _purchases = new();
    readonly Dictionary<ActiveQuest, List<(ActiveQuestStep Step, ActiveQuestTask Task, long Cost)>> _quests = new();

    // One lookup per character, separate from the general item index. A quest can ask for the same
    // item several times, and its individual tasks can already be complete.
    public static Dictionary<Item, ItemProgress> Index(Game game)
    {
        var items = new Dictionary<Item, ItemProgress>(ReferenceEqualityComparer.Instance);
        IEnumerable<(ItemProgress Progress, long Amount)> Costs(RecipeIngredients? ingredients)
        {
            if (ingredients == null) yield break;
            foreach (var group in ingredients.Items.Where(q => q.Quantity > 0).GroupBy(q => q.Item))
            {
                if (!items.TryGetValue(group.Key, out var progress)) items[group.Key] = progress = new();
                yield return (progress, group.Sum(q => (long)q.Quantity));
            }
        }

        foreach (var entity in game.Entities.GetAllObjects())
        {
            if (entity is ShopEntity store)
                foreach (var purchase in store.Shop.Purchases.Distinct())
                {
                    // Some one-off items, including tool belts, are purchases without the upgrade flag.
                    if (purchase.DefaultBuyLimit is <= 0 or int.MaxValue) continue;
                    foreach (var (progress, cost) in Costs(purchase.Costs))
                        progress._purchases.Add((store.Shop, purchase, cost));
                }
            if (entity is QuestsEntity journal)
                foreach (var quest in journal.Quests.ActiveQuests.Values)
                    foreach (var step in quest.ActiveSteps)
                        foreach (var task in step.ActiveTasks)
                            foreach (var (progress, cost) in Costs(task.Costs))
                            {
                                if (!progress._quests.TryGetValue(quest, out var tasks)) progress._quests[quest] = tasks = new();
                                tasks.Add((step, task, cost));
                            }
        }
        return items;
    }

    // Read only this item's live records. Meeting a cost is different from handing the items in.
    public Counts Read(int bank)
    {
        long bought = 0, limit = 0, shopCost = 0, questCost = 0;
        int completed = 0, quests = 0;
        checked
        {
            foreach (var (shop, purchase, cost) in _purchases)
            {
                if (purchase.DisplayRequirements?.AreMet == false || purchase.Category?.DisplayRequirements?.AreMet == false) continue;
                int remaining = Math.Clamp(shop.CapPurchaseQuantity(purchase, purchase.DefaultBuyLimit), 0, purchase.DefaultBuyLimit);
                bought += purchase.DefaultBuyLimit - remaining;
                limit += purchase.DefaultBuyLimit;
                shopCost += cost * remaining;
            }
            foreach (var (quest, tasks) in _quests)
            {
                if (quest.DisplayRequirements?.AreMet == false || quest.Category?.DisplayRequirements?.AreMet == false) continue;
                bool done = quest.State is QuestState.Completed or QuestState.Claimed;
                bool visible = false;
                foreach (var (step, task, cost) in tasks)
                {
                    if (!step.StepVisible || !task.TaskVisible) continue;
                    visible = true;
                    if (!done && step.State != QuestStepState.Complete && task.State != QuestStepState.Complete)
                        questCost += cost;
                }
                if (!visible) continue;
                quests++;
                if (done) completed++;
            }
            return new(bought, limit, shopCost, completed, quests, questCost, Math.Max(0, shopCost + questCost - bank));
        }
    }
}
