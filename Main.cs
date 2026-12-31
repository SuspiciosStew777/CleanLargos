using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using SRML;
using SRML.SR;
using SRML.Utils;
using UnityEngine;

namespace TrueSelfLargoMod
{
    public class Main : ModEntryPoint
    {
        // Порядок в этом массиве определяет единое каноническое название и цвет пары (как в ванильной игре)
        public static readonly Identifiable.Id[] BaseSlimes = new Identifiable.Id[]
        {
            Identifiable.Id.PINK_SLIME,
            Identifiable.Id.ROCK_SLIME,
            Identifiable.Id.TABBY_SLIME,
            Identifiable.Id.PHOSPHOR_SLIME,
            Identifiable.Id.RAD_SLIME,
            Identifiable.Id.BOOM_SLIME,
            Identifiable.Id.HONEY_SLIME,
            Identifiable.Id.HUNTER_SLIME,
            Identifiable.Id.CRYSTAL_SLIME,
            Identifiable.Id.QUANTUM_SLIME,
            Identifiable.Id.DERVISH_SLIME,
            Identifiable.Id.MOSAIC_SLIME,
            Identifiable.Id.TANGLE_SLIME
        };

        public static readonly Dictionary<Identifiable.Id, Identifiable.Id> CleanSlimeMap =
            new Dictionary<Identifiable.Id, Identifiable.Id>();

        public static readonly Dictionary<Identifiable.Id, Identifiable.Id> ReverseCleanMap =
            new Dictionary<Identifiable.Id, Identifiable.Id>();

        public static readonly Dictionary<string, Identifiable.Id> AdvLargoMap =
            new Dictionary<string, Identifiable.Id>();

        public static readonly Dictionary<Identifiable.Id, Identifiable.Id[]> AdvParentsMap =
            new Dictionary<Identifiable.Id, Identifiable.Id[]>();

        public static readonly Dictionary<Identifiable.Id, string> RuSlimeNames =
            new Dictionary<Identifiable.Id, string>
        {
            { Identifiable.Id.PINK_SLIME, "розовый ларго" },
            { Identifiable.Id.ROCK_SLIME, "скалистый ларго" },
            { Identifiable.Id.TABBY_SLIME, "мяуровый ларго" },
            { Identifiable.Id.PHOSPHOR_SLIME, "фосфорный ларго" },
            { Identifiable.Id.RAD_SLIME, "рад-ларго" },
            { Identifiable.Id.BOOM_SLIME, "бум-ларго" },
            { Identifiable.Id.HONEY_SLIME, "медовый ларго" },
            { Identifiable.Id.HUNTER_SLIME, "охотник-ларго" },
            { Identifiable.Id.CRYSTAL_SLIME, "кристальный ларго" },
            { Identifiable.Id.QUANTUM_SLIME, "квантовый ларго" },
            { Identifiable.Id.DERVISH_SLIME, "дервиш-ларго" },
            { Identifiable.Id.MOSAIC_SLIME, "мозаичный ларго" },
            { Identifiable.Id.TANGLE_SLIME, "ларго-вьюнок" }
        };

        public static readonly Dictionary<Identifiable.Id, string> RuAdjNames =
            new Dictionary<Identifiable.Id, string>
        {
            { Identifiable.Id.PINK_SLIME, "розово" },
            { Identifiable.Id.ROCK_SLIME, "скалисто" },
            { Identifiable.Id.TABBY_SLIME, "мяурово" },
            { Identifiable.Id.PHOSPHOR_SLIME, "фосфорно" },
            { Identifiable.Id.RAD_SLIME, "рад" },
            { Identifiable.Id.BOOM_SLIME, "бум" },
            { Identifiable.Id.HONEY_SLIME, "медово" },
            { Identifiable.Id.HUNTER_SLIME, "охотник" },
            { Identifiable.Id.CRYSTAL_SLIME, "кристально" },
            { Identifiable.Id.QUANTUM_SLIME, "квантово" },
            { Identifiable.Id.DERVISH_SLIME, "дервиш" },
            { Identifiable.Id.MOSAIC_SLIME, "мозаично" },
            { Identifiable.Id.TANGLE_SLIME, "вьюнок" }
        };

        private static readonly Dictionary<Identifiable.Id, PediaDirector.Id> PediaMap =
            new Dictionary<Identifiable.Id, PediaDirector.Id>
        {
            { Identifiable.Id.PINK_SLIME, PediaDirector.Id.PINK_SLIME },
            { Identifiable.Id.ROCK_SLIME, PediaDirector.Id.ROCK_SLIME },
            { Identifiable.Id.TABBY_SLIME, PediaDirector.Id.TABBY_SLIME },
            { Identifiable.Id.PHOSPHOR_SLIME, PediaDirector.Id.PHOSPHOR_SLIME },
            { Identifiable.Id.RAD_SLIME, PediaDirector.Id.RAD_SLIME },
            { Identifiable.Id.BOOM_SLIME, PediaDirector.Id.BOOM_SLIME },
            { Identifiable.Id.HONEY_SLIME, PediaDirector.Id.HONEY_SLIME },
            { Identifiable.Id.HUNTER_SLIME, PediaDirector.Id.HUNTER_SLIME },
            { Identifiable.Id.CRYSTAL_SLIME, PediaDirector.Id.CRYSTAL_SLIME },
            { Identifiable.Id.QUANTUM_SLIME, PediaDirector.Id.QUANTUM_SLIME },
            { Identifiable.Id.DERVISH_SLIME, PediaDirector.Id.DERVISH_SLIME },
            { Identifiable.Id.MOSAIC_SLIME, PediaDirector.Id.MOSAIC_SLIME },
            { Identifiable.Id.TANGLE_SLIME, PediaDirector.Id.TANGLE_SLIME }
        };

        public static string GetCanonicalPairKey(Identifiable.Id a, Identifiable.Id b)
        {
            int idxA = Array.IndexOf(BaseSlimes, a);
            int idxB = Array.IndexOf(BaseSlimes, b);
            return (idxA <= idxB) ? (a + "_" + b) : (b + "_" + a);
        }

        public override void PreLoad()
        {
            foreach (var slimeId in BaseSlimes)
            {
                string shortName = slimeId.ToString().Replace("_SLIME", "");
                Identifiable.Id cleanId = EnumPatcher.AddEnumValue<Identifiable.Id>("CLEAN_" + shortName + "_SLIME");

                CleanSlimeMap[slimeId] = cleanId;
                ReverseCleanMap[cleanId] = slimeId;
                Identifiable.LARGO_CLASS.Add(cleanId);
                Identifiable.SLIME_CLASS.Add(cleanId);
            }

            // Создаем 78 уникальных пар (i < j), чтобы порядок родителей не создавал дубликатов
            for (int i = 0; i < BaseSlimes.Length; i++)
            {
                for (int j = i + 1; j < BaseSlimes.Length; j++)
                {
                    Identifiable.Id base1 = BaseSlimes[i];
                    Identifiable.Id base2 = BaseSlimes[j];

                    string s1 = base1.ToString().Replace("_SLIME", "");
                    string s2 = base2.ToString().Replace("_SLIME", "");
                    Identifiable.Id advId = EnumPatcher.AddEnumValue<Identifiable.Id>("ADV_" + s1 + "_" + s2 + "_LARGO");

                    AdvLargoMap[base1 + "_" + base2] = advId;
                    AdvParentsMap[advId] = new Identifiable.Id[] { base1, base2 };
                    Identifiable.LARGO_CLASS.Add(advId);
                    Identifiable.SLIME_CLASS.Add(advId);
                }
            }

            HarmonyInstance.PatchAll();
        }
        private static string GetCleanWord(MessageDirector.Lang lang)
        {
            switch (lang)
            {
                case MessageDirector.Lang.RU: return "Чистый";
                case MessageDirector.Lang.ES: return "Puro";
                case MessageDirector.Lang.DE: return "Reiner";
                case MessageDirector.Lang.FR: return "Pur";
                case MessageDirector.Lang.PT: return "Puro";
                case MessageDirector.Lang.JA: return "ピュア";
                case MessageDirector.Lang.ZH: return "纯净";
                case MessageDirector.Lang.KO: return "순수";
                case MessageDirector.Lang.SV: return "Ren";
                default: return "Clean";
            }
        }

        private static string GetAdvWord(MessageDirector.Lang lang)
        {
            switch (lang)
            {
                case MessageDirector.Lang.RU: return "Продвинутый";
                case MessageDirector.Lang.ES: return "Avanzado";
                case MessageDirector.Lang.DE: return "Erweiterter";
                case MessageDirector.Lang.FR: return "Avancé";
                case MessageDirector.Lang.PT: return "Avançado";
                case MessageDirector.Lang.JA: return "アドバンス";
                case MessageDirector.Lang.ZH: return "进阶";
                case MessageDirector.Lang.KO: return "고급";
                case MessageDirector.Lang.SV: return "Avancerad";
                default: return "Advanced";
            }
        }

        public override void Load()
        {
            SlimeDefinitions defs = GameContext.Instance.SlimeDefinitions;
            MessageDirector msgDir = GameContext.Instance.MessageDirector;
            MessageDirector.Lang lang = msgDir != null ? msgDir.GetCultureLang() : MessageDirector.Lang.EN;

            string cleanWord = GetCleanWord(lang);
            string advWord = GetAdvWord(lang);

            // 1. 13 Чистых ларго (масштаб 1.85)
            foreach (var pair in CleanSlimeMap)
            {
                Identifiable.Id baseId = pair.Key;
                Identifiable.Id cleanId = pair.Value;

                SlimeDefinition baseDef = defs.GetSlimeByIdentifiableId(baseId);
                GameObject basePrefab = GameContext.Instance.LookupDirector.GetPrefab(baseId);
                if (baseDef == null || basePrefab == null) continue;

                SlimeDefinition cleanDef = ScriptableObject.CreateInstance<SlimeDefinition>();
                cleanDef.Name = "Clean " + baseDef.Name + " Largo";
                cleanDef.IdentifiableId = cleanId;
                cleanDef.IsLargo = true;
                cleanDef.CanLargofy = false;
                cleanDef.BaseSlimes = new SlimeDefinition[] { baseDef, baseDef };
                cleanDef.BaseModule = baseDef.BaseModule;
                cleanDef.SlimeModules = baseDef.SlimeModules;
                cleanDef.Sounds = baseDef.Sounds;
                cleanDef.FavoriteToys = baseDef.FavoriteToys;
                cleanDef.AppearancesDefault = baseDef.AppearancesDefault;
                cleanDef.AppearancesDynamic = baseDef.AppearancesDynamic;

                cleanDef.Diet = new SlimeDiet
                {
                    MajorFoodGroups = baseDef.Diet.MajorFoodGroups,
                    Favorites = baseDef.Diet.Favorites,
                    Produces = baseDef.Diet.Produces,
                    AdditionalFoods = baseDef.Diet.AdditionalFoods,
                    FavoriteProductionCount = 2
                };

                GameObject cleanPrefab = PrefabUtils.CopyPrefab(basePrefab);
                cleanPrefab.name = "slime_" + cleanId;
                cleanPrefab.GetComponent<Identifiable>().id = cleanId;
                cleanPrefab.transform.localScale = Vector3.one * 1.85f;
                cleanPrefab.GetComponent<Vacuumable>().size = Vacuumable.Size.LARGE;
                cleanPrefab.GetComponent<SlimeEat>().slimeDefinition = cleanDef;

                var app = cleanPrefab.GetComponent<SlimeAppearanceApplicator>();
                if (app != null && baseDef.AppearancesDefault != null && baseDef.AppearancesDefault.Length > 0)
                {
                    app.SlimeDefinition = baseDef;
                    app.Appearance = baseDef.AppearancesDefault[0];
                }

                var fixer = cleanPrefab.AddComponent<SelfLargoFixer>();
                fixer.base1Id = baseId;
                fixer.base2Id = Identifiable.Id.NONE;
                fixer.makeFeral = (baseId == Identifiable.Id.HUNTER_SLIME);

                SlimeRegistry.RegisterSlimeDefinition(cleanDef);
                LookupRegistry.RegisterIdentifiablePrefab(cleanPrefab);

                if (PediaMap.TryGetValue(baseId, out PediaDirector.Id pediaId))
                {
                    PediaRegistry.RegisterIdentifiableMapping(pediaId, cleanId);
                }

                string displayName = (lang == MessageDirector.Lang.RU && RuSlimeNames.ContainsKey(baseId))
                    ? cleanWord + " " + RuSlimeNames[baseId]
                    : cleanWord + " " + baseDef.Name + " Largo";
                TranslationPatcher.AddActorTranslation("l." + cleanId.ToString().ToLower(), displayName);
            }
            // 2. 78 Уникальных Продвинутых ларго (масштаб 2.15, оригинальная скомбинированная внешность ванильного ларго)
            foreach (var pair in AdvParentsMap)
            {
                Identifiable.Id advId = pair.Key;
                Identifiable.Id base1 = pair.Value[0];
                Identifiable.Id base2 = pair.Value[1];

                SlimeDefinition def1 = defs.GetSlimeByIdentifiableId(base1);
                SlimeDefinition def2 = defs.GetSlimeByIdentifiableId(base2);
                if (def1 == null || def2 == null) continue;

                // Берем ванильного ларго этой пары — у него уже есть оригинальные цвета и аксессуары обоих родителей!
                SlimeDefinition vanillaLargo = defs.GetLargoByBaseSlimes(def1, def2);
                GameObject sourcePrefab = vanillaLargo != null
                    ? GameContext.Instance.LookupDirector.GetPrefab(vanillaLargo.IdentifiableId)
                    : GameContext.Instance.LookupDirector.GetPrefab(base1);

                if (sourcePrefab == null) continue;

                SlimeDefinition advDef = ScriptableObject.CreateInstance<SlimeDefinition>();
                advDef.Name = "Advanced " + def1.Name + " " + def2.Name + " Largo";
                advDef.IdentifiableId = advId;
                advDef.IsLargo = true;
                advDef.CanLargofy = false;
                advDef.BaseSlimes = new SlimeDefinition[] { def1, def2 };
                advDef.BaseModule = vanillaLargo != null ? vanillaLargo.BaseModule : def1.BaseModule;
                advDef.SlimeModules = vanillaLargo != null ? vanillaLargo.SlimeModules : def1.SlimeModules;
                advDef.Sounds = vanillaLargo != null ? vanillaLargo.Sounds : def1.Sounds;
                advDef.FavoriteToys = vanillaLargo != null ? vanillaLargo.FavoriteToys : def1.FavoriteToys;
                SlimeAppearance baseVApp = vanillaLargo != null ? advDef.AppearancesDefault[0] : def1.AppearancesDefault[0]; SlimeAppearance advCustomApp = UnityEngine.Object.Instantiate(baseVApp); advCustomApp.name = "AdvContrast_" + advId; if (advCustomApp.Structures != null && advCustomApp.Structures.Length > 1) { var newStructs = new SlimeAppearanceStructure[advCustomApp.Structures.Length]; newStructs[0] = advCustomApp.Structures[0]; Material[] mat1 = (def1.AppearancesDefault[0].Structures != null && def1.AppearancesDefault[0].Structures.Length > 0) ? def1.AppearancesDefault[0].Structures[0].DefaultMaterials : null; Material[] mat2 = (def2.AppearancesDefault[0].Structures != null && def2.AppearancesDefault[0].Structures.Length > 0) ? def2.AppearancesDefault[0].Structures[0].DefaultMaterials : null; for (int k = 1; k < newStructs.Length; k++) { var st = new SlimeAppearanceStructure(advCustomApp.Structures[k]); Material[] targetMat = (k % 2 == 1) ? mat2 : mat1; if (targetMat != null && targetMat.Length > 0) st.DefaultMaterials = targetMat; newStructs[k] = st; } advCustomApp.Structures = newStructs; } advDef.AppearancesDefault = new SlimeAppearance[] { advCustomApp };
                advDef.AppearancesDynamic = vanillaLargo != null ? vanillaLargo.AppearancesDynamic : def1.AppearancesDynamic;

                List<SlimeEat.FoodGroup> groups = new List<SlimeEat.FoodGroup>(def1.Diet.MajorFoodGroups);
                foreach (var fg in def2.Diet.MajorFoodGroups)
                {
                    if (!groups.Contains(fg)) groups.Add(fg);
                }

                List<Identifiable.Id> favs = new List<Identifiable.Id>(def1.Diet.Favorites);
                foreach (var f in def2.Diet.Favorites)
                {
                    if (!favs.Contains(f)) favs.Add(f);
                }

                List<Identifiable.Id> produces = new List<Identifiable.Id>(def1.Diet.Produces);
                foreach (var p in def2.Diet.Produces)
                {
                    if (!produces.Contains(p)) produces.Add(p);
                }

                advDef.Diet = new SlimeDiet
                {
                    MajorFoodGroups = groups.ToArray(),
                    Favorites = favs.ToArray(),
                    Produces = produces.ToArray(),
                    AdditionalFoods = def1.Diet.AdditionalFoods,
                    FavoriteProductionCount = 2
                };

                GameObject advPrefab = PrefabUtils.CopyPrefab(sourcePrefab);
                advPrefab.name = "slime_" + advId;
                advPrefab.GetComponent<Identifiable>().id = advId;
                advPrefab.transform.localScale = Vector3.one * 2.15f; // +0.3 к размеру 1.85
                advPrefab.GetComponent<Vacuumable>().size = Vacuumable.Size.LARGE;
                advPrefab.GetComponent<SlimeEat>().slimeDefinition = advDef;

                var app = advPrefab.GetComponent<SlimeAppearanceApplicator>();
                if (app != null && vanillaLargo != null && vanillaLargo.AppearancesDefault != null && vanillaLargo.AppearancesDefault.Length > 0)
                {
                    app.SlimeDefinition = vanillaLargo;
                    app.Appearance = advDef.AppearancesDefault[0];
                }

                var fixer = advPrefab.AddComponent<SelfLargoFixer>();
                fixer.base1Id = base1;
                fixer.base2Id = base2;
                fixer.makeFeral = (base1 == Identifiable.Id.HUNTER_SLIME || base2 == Identifiable.Id.HUNTER_SLIME);

                SlimeRegistry.RegisterSlimeDefinition(advDef);
                LookupRegistry.RegisterIdentifiablePrefab(advPrefab);

                if (PediaMap.TryGetValue(base1, out PediaDirector.Id pediaId))
                {
                    PediaRegistry.RegisterIdentifiableMapping(pediaId, advId);
                }

                string advDisplayName = (lang == MessageDirector.Lang.RU && RuAdjNames.ContainsKey(base1) && RuSlimeNames.ContainsKey(base2))
                    ? advWord + " " + RuAdjNames[base1] + "-" + RuSlimeNames[base2]
                    : advWord + " " + def1.Name + " " + def2.Name + " Largo";
                TranslationPatcher.AddActorTranslation("l." + advId.ToString().ToLower(), advDisplayName);
            }

            foreach (var baseId in BaseSlimes)
            {
                SlimeDefinition d = defs.GetSlimeByIdentifiableId(baseId);
                if (d != null) d.Diet.RefreshEatMap(defs, d);
            }
            foreach (var cleanId in CleanSlimeMap.Values)
            {
                SlimeDefinition d = defs.GetSlimeByIdentifiableId(cleanId);
                if (d != null) d.Diet.RefreshEatMap(defs, d);
            }
            foreach (var advId in AdvParentsMap.Keys)
            {
                SlimeDefinition d = defs.GetSlimeByIdentifiableId(advId);
                if (d != null) d.Diet.RefreshEatMap(defs, d);
            }
        }
    }
    public class SelfLargoFixer : MonoBehaviour
    {
        public Identifiable.Id base1Id;
        public Identifiable.Id base2Id;
        public bool makeFeral = false;

        private void Start()
        {
            if (makeFeral)
            {
                SlimeFeral feral = GetComponent<SlimeFeral>();
                if (feral == null)
                {
                    feral = gameObject.AddComponent<SlimeFeral>();
                }
                feral.SetFeral();
            }
            StartCoroutine(EnsureValidVisuals());
        }

        private void OnEnable()
        {
            StartCoroutine(EnsureValidVisuals());
        }

        private IEnumerator EnsureValidVisuals()
        {
            yield return null;
            if (this == null) yield break;

            var ident = GetComponent<Identifiable>();
            if (base1Id == Identifiable.Id.NONE && ident != null)
            {
                if (Main.ReverseCleanMap.TryGetValue(ident.id, out Identifiable.Id cBase))
                {
                    base1Id = cBase;
                    base2Id = Identifiable.Id.NONE;
                }
                else if (Main.AdvParentsMap.TryGetValue(ident.id, out Identifiable.Id[] parents))
                {
                    base1Id = parents[0];
                    base2Id = parents[1];
                }
            }

            var app = GetComponent<SlimeAppearanceApplicator>();
            SlimeDefinitions defs = GameContext.Instance.SlimeDefinitions;
            SlimeDefinition visualDef = defs.GetSlimeByIdentifiableId(base1Id);

            if (base2Id != Identifiable.Id.NONE)
            {
                SlimeDefinition d1 = defs.GetSlimeByIdentifiableId(base1Id);
                SlimeDefinition d2 = defs.GetSlimeByIdentifiableId(base2Id);
                SlimeDefinition vLargo = defs.GetLargoByBaseSlimes(d1, d2);
                if (vLargo != null) visualDef = vLargo;
            }

            if (app != null && visualDef != null && visualDef.AppearancesDefault != null && visualDef.AppearancesDefault.Length > 0)
            {
                app.SlimeDefinition = visualDef;
                app.Appearance = visualDef.AppearancesDefault[0];
                app.ApplyAppearance();
                yield return null;
                if (this == null) yield break;
            }

            foreach (var r in GetComponentsInChildren<Renderer>(true))
            {
                if (r != null) r.enabled = true;
            }
        }
    }

    [HarmonyPatch(typeof(SlimeDiet), "RefreshEatMap")]
    public static class CustomLargoDietPatch
    {
        public static void Postfix(SlimeDiet __instance, SlimeDefinition definition)
        {
            if (definition == null) return;

            if (!definition.IsLargo && Main.CleanSlimeMap.TryGetValue(definition.IdentifiableId, out Identifiable.Id cleanId))
            {
                if (definition.Diet.Produces != null && definition.Diet.Produces.Length > 0)
                {
                    Identifiable.Id ownPlort = definition.Diet.Produces[0];
                    if (!__instance.EatMap.Exists(e => e.eats == ownPlort))
                    {
                        __instance.EatMap.Add(new SlimeDiet.EatMapEntry
                        {
                            eats = ownPlort,
                            becomesId = cleanId,
                            producesId = Identifiable.Id.NONE,
                            isFavorite = false,
                            minDrive = 0f
                        });
                    }
                }
            }

            if (Main.ReverseCleanMap.TryGetValue(definition.IdentifiableId, out Identifiable.Id base1))
            {
                SlimeDefinitions defs = GameContext.Instance.SlimeDefinitions;
                foreach (var base2 in Main.BaseSlimes)
                {
                    if (base1 == base2) continue;

                    SlimeDefinition def2 = defs.GetSlimeByIdentifiableId(base2);
                    if (def2 == null || def2.Diet.Produces == null || def2.Diet.Produces.Length == 0) continue;

                    Identifiable.Id foreignPlort = def2.Diet.Produces[0];
                    string canonicalKey = Main.GetCanonicalPairKey(base1, base2);

                    if (Main.AdvLargoMap.TryGetValue(canonicalKey, out Identifiable.Id advId))
                    {
                        __instance.EatMap.RemoveAll(e => e.eats == foreignPlort);
                        __instance.EatMap.Add(new SlimeDiet.EatMapEntry
                        {
                            eats = foreignPlort,
                            becomesId = advId,
                            producesId = Identifiable.Id.NONE,
                            isFavorite = false,
                            minDrive = 0f
                        });
                    }
                }
            }
        }
    }

    // Двойной выброс плортов и для Чистых ларго (2/4), и для Продвинутых ларго (по 2 плорта каждого родителя = 4/8)
    [HarmonyPatch]
    public static class NativeDoublePlortPatch
    {
        static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(SlimeEat), "ProduceAfterDelay");
        }

        static void Prefix(SlimeEat __instance, ref int count)
        {
            if (__instance == null || __instance.slimeDefinition == null) return;
            Identifiable.Id slimeId = __instance.slimeDefinition.IdentifiableId;

            if (Main.ReverseCleanMap.ContainsKey(slimeId) || Main.AdvParentsMap.ContainsKey(slimeId))
            {
                count *= 2;
            }
        }
    }
}
