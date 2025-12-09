using BepInEx;
using R2API;
using R2API.Utils;
using RoR2;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace ArtifactsOfThePure.Artifacts
{

    public class ArtifactOfEvaporation
    {
        public static bool enabled = true;
        public static ArtifactDef artifact;


        // We need the death counter to persist through our functions, and therefore make it a class field.
        private static int deathCount;

        // The Awake() method is run at the very start when the game is initialized.
        public ArtifactOfEvaporation()
        {
            deathCount = 0;

            if (!enabled) return;
            artifact = ScriptableObject.CreateInstance<ArtifactDef>();
            artifact.cachedName = "ArtifactOfPureEvaporation";
            artifact.nameToken = "ARTIFACT_OF_PURE_EVAPORATION_NAME";
            artifact.descriptionToken = "ARTIFACT_OF_PURE_EVAPORATION_DESC";
            artifact.smallIconDeselectedSprite = ArtifactsOfThePure.assetBundle.LoadAsset<Sprite>("texArtifactEvaporationDisabled.png");
            artifact.smallIconSelectedSprite = ArtifactsOfThePure.assetBundle.LoadAsset<Sprite>("texArtifactEvaporationEnabled.png");
            ArtifactsOfThePure.FixScriptableObjectName(artifact);
            ContentAddition.AddArtifactDef(artifact);

            // But now we have defined an item, but it doesn't do anything yet. So we'll need to define that ourselves.
            GlobalEventManager.onCharacterDeathGlobal += GlobalEventManager_onCharacterDeathGlobal;
        }

        private void GlobalEventManager_onCharacterDeathGlobal(DamageReport report)
        {
            Log.Debug("A character has died, checking for items to evaporate...");
            var deadBody = report.victimBody;

            // We need an inventory to do check for our item
            if (deadBody.inventory && deadBody.isPlayerControlled && getInventoryCount(deadBody.inventory) >= deathCount)
            {
                deathCount++; // Only count deaths that trigger precipitation

                Log.Debug($"Found {deadBody.inventory.itemAcquisitionOrder.Count} water drops to potentially evaporate");
                List<ItemIndex> itemList = new List<ItemIndex>(deadBody.inventory.itemAcquisitionOrder)
                    .Where(item => ItemCatalog.GetItemDef(item).tier != ItemTier.NoTier && !excludedItems().Contains(item))
                    .ToList();
                Log.Debug($"After ignoring blacklist items, only {itemList.Count} water drops remain");
                // If nothing left, bail out
                if (itemList.Count == 0)
                {
                    Log.Debug("...no items left to evaporate, only the planet survives");
                    return;
                }

                Dictionary<ItemIndex, int> evaporatedItems = new Dictionary<ItemIndex, int>();
                Util.ShuffleList(itemList); 
                int numberOfItemsToEvaporate = Mathf.Min(deathCount, itemList.Count);

                for (int i = 0; i < numberOfItemsToEvaporate; i++)
                {
                    if (itemList.Count == 0) break; //to safeguard if the item has been lost due to some reason
                    var picked = itemList[Random.Range(0, itemList.Count)];
                    deadBody.inventory.RemoveItem(picked, 1);
                    evaporatedItems[picked] = evaporatedItems.GetValueOrDefault(picked, 0) + 1;
                }

                StringBuilder sb = new StringBuilder();
                foreach (var kvp in evaporatedItems)
                {
                    var pdef = PickupCatalog.GetPickupDef(PickupCatalog.FindPickupIndex(kvp.Key));
                    sb.AppendLine($" - {kvp.Value}x {pdef.nameToken}");
                }

                Log.Info($"Evaporated...\n{sb.ToString()} \n...so {deadBody.GetDisplayName()} can rain down once more...");
                Stage.instance.RespawnCharacter(report.victimBody.master);
            }
        }

        private HashSet<ItemIndex> excludedItems()
        {
            return new HashSet<ItemIndex>
            {
                RoR2Content.Items.CaptainDefenseMatrix.itemIndex
            };
        }

        private int getInventoryCount(Inventory inventory)
        {
            return inventory.GetTotalItemCountOfTier(ItemTier.Tier1) + 
                inventory.GetTotalItemCountOfTier(ItemTier.Tier2) +
                inventory.GetTotalItemCountOfTier(ItemTier.Tier3) +
                inventory.GetTotalItemCountOfTier(ItemTier.Boss) +
                inventory.GetTotalItemCountOfTier(ItemTier.Lunar) +
                inventory.GetTotalItemCountOfTier(ItemTier.VoidTier1) +
                inventory.GetTotalItemCountOfTier(ItemTier.VoidTier2) +
                inventory.GetTotalItemCountOfTier(ItemTier.VoidTier3) +
                inventory.GetTotalItemCountOfTier(ItemTier.VoidBoss);
        }
    }
}
