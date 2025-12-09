using ArtifactsOfThePure.Artifacts;
using BepInEx;
using BepInEx.Configuration;
using R2API;
using R2API.Utils;
using RoR2;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEngine;
using static Rewired.Controller;
using static RoR2.PlatformID;
using static UnityEngine.UI.Image;

namespace ArtifactsOfThePure
{
    [BepInDependency(ItemAPI.PluginGUID)]
    [BepInDependency(LanguageAPI.PluginGUID)]
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    [NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.EveryoneNeedSameModVersion)]
    public class ArtifactsOfThePure : BaseUnityPlugin
    {
        public const string PluginAuthor = "Safdos";
        public const string PluginName = "ArtifactsOfThePure";
        public const string PluginGUID = "com." + PluginAuthor + "." + PluginName;
        public const string PluginVersion = "1.0.0";
        public static bool artifactPotentialLoaded = false;
        public static AssetBundle assetBundle;
        public static GameModeIndex SimulacrumIndex;
        public static PluginInfo pluginInfo;
        public void Awake()
        {

            Log.Init(Logger);
            pluginInfo = Info;
            new LanguageTokens();
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("ArtifactsOfThePure.riskyartifactsbundle"))
            {
                assetBundle = AssetBundle.LoadFromStream(stream);
            }

            ReadConfig();

            On.RoR2.GameModeCatalog.LoadGameModes += (orig) =>
            {
                orig();
                SimulacrumIndex = GameModeCatalog.FindGameModeIndex("InfiniteTowerRun");
            };

            new ArtifactOfEvaporation();

        }

        public void ReadConfig()
        {

            ArtifactOfEvaporation.enabled = base.Config.Bind<bool>(new ConfigDefinition("Evaporation", "Enable Artifact"), true,
                new ConfigDescription("Allows this artifact to be selected.")).Value;

        }

        public static void FixScriptableObjectName(ArtifactDef ad)
        {
            (ad as ScriptableObject).name = ad.cachedName;
        }


    }
}
