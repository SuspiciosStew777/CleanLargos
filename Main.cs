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
            foreach (var pair in AdvParentsMap)
            {
                Identifiable.Id advId = pair.Key;
                Identifiable.Id base1 = pair.Value[0];
                Identifiable.Id base2 = pair.Value[1];

                SlimeDefinition def1 = defs.GetSlimeByIdentifiableId(base1);
                SlimeDefinition def2 = defs.GetSlimeByIdentifiableId(base2);
                if (def1 == null || def2 == null) continue;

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
                advDef.BaseSlimes = new SlimeDefinition[0];
                advDef.BaseModule = vanillaLargo != null ? vanillaLargo.BaseModule : def1.BaseModule;
                advDef.SlimeModules = vanillaLargo != null ? vanillaLargo.SlimeModules : def1.SlimeModules;
                advDef.Sounds = vanillaLargo != null ? vanillaLargo.Sounds : def1.Sounds;
                advDef.FavoriteToys = vanillaLargo != null ? vanillaLargo.FavoriteToys : def1.FavoriteToys;
                advDef.AppearancesDefault = vanillaLargo != null ? vanillaLargo.AppearancesDefault : def1.AppearancesDefault;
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
                advPrefab.transform.localScale = Vector3.one * 2.15f;
                advPrefab.GetComponent<Vacuumable>().size = Vacuumable.Size.LARGE;
                advPrefab.GetComponent<SlimeEat>().slimeDefinition = advDef;

                var app = advPrefab.GetComponent<SlimeAppearanceApplicator>();
                if (app != null && vanillaLargo != null && vanillaLargo.AppearancesDefault != null && vanillaLargo.AppearancesDefault.Length > 0)
                {
                    app.SlimeDefinition = vanillaLargo;
                    app.Appearance = vanillaLargo.AppearancesDefault[0];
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
        }
    }
    public class SelfLargoFixer : MonoBehaviour
    {
        public Identifiable.Id base1Id;
        public Identifiable.Id base2Id;
        public bool makeFeral = false;
        private bool initialized = false;

        private void Start()
        {
            if (initialized) return;
            initialized = true;

            if (makeFeral)
            {
                SlimeFeral feral = GetComponent<SlimeFeral>();
                if (feral == null)
                {
                    feral = gameObject.AddComponent<SlimeFeral>();
                }
                feral.SetFeral();
            }
            StartCoroutine(ApplyOnceRoutine());
        }

        private static SlimeAppearance GetActiveAppearance(SlimeDefinition def)
        {
            if (SceneContext.Instance != null && SceneContext.Instance.SlimeAppearanceDirector != null)
            {
                SlimeAppearance chosen = SceneContext.Instance.SlimeAppearanceDirector.GetChosenSlimeAppearance(def);
                if (chosen != null) return chosen;
            }
            return (def.AppearancesDefault != null && def.AppearancesDefault.Length > 0) ? def.AppearancesDefault[0] : null;
        }

        private static SlimeAppearance GetContrastAppearance(SlimeDefinition d1, SlimeDefinition d2, SlimeDefinition vLargo)
        {
            SlimeAppearance baseApp = GetActiveAppearance(vLargo);
            SlimeAppearance app1 = GetActiveAppearance(d1);
            SlimeAppearance app2 = GetActiveAppearance(d2);

            if (baseApp == null || app1 == null || app2 == null) return baseApp;

            SlimeAppearance custom = UnityEngine.Object.Instantiate(baseApp);
            custom.name = "Contrast_" + d1.IdentifiableId + "_" + d2.IdentifiableId + "_" + app1.name + "_" + app2.name;
            custom.ColorPalette = app1.ColorPalette;

            if (custom.Structures != null && custom.Structures.Length > 0)
            {
                var structs = new SlimeAppearanceStructure[custom.Structures.Length];
                for (int i = 0; i < custom.Structures.Length; i++)
                {
                    var st = new SlimeAppearanceStructure(custom.Structures[i]);
                    if (i == 0)
                    {
                        if (app1.Structures != null && app1.Structures.Length > 0 && app1.Structures[0].DefaultMaterials != null)
                        {
                            st.DefaultMaterials = app1.Structures[0].DefaultMaterials;
                        }
                    }
                    else
                    {
                        Material[] mat2 = null;
                        if (app2.Structures != null && app2.Structures.Length > 1 && app2.Structures[1].DefaultMaterials != null && app2.Structures[1].DefaultMaterials.Length > 0)
                        {
                            mat2 = app2.Structures[1].DefaultMaterials;
                        }
                        else if (app2.Structures != null && app2.Structures.Length > 0 && app2.Structures[0].DefaultMaterials != null && app2.Structures[0].DefaultMaterials.Length > 0)
                        {
                            mat2 = app2.Structures[0].DefaultMaterials;
                        }

                        if (mat2 != null)
                        {
                            st.DefaultMaterials = mat2;
                        }
                    }
                    structs[i] = st;
                }

                // Принудительно добавляем антенки и крылья Фосфорного слайма (с учетом его текущего Тайного стиля)
                SlimeDefinition phosphorDef = (d1.IdentifiableId == Identifiable.Id.PHOSPHOR_SLIME) ? d1 :
                                              (d2.IdentifiableId == Identifiable.Id.PHOSPHOR_SLIME ? d2 : null);

                if (phosphorDef != null)
                {
                    SlimeAppearance pApp = GetActiveAppearance(phosphorDef);
                    if (pApp != null && pApp.Structures != null && pApp.Structures.Length > 1)
                    {
                        var structList = new List<SlimeAppearanceStructure>(structs);
                        for (int p = 1; p < pApp.Structures.Length; p++)
                        {
                            var pStruct = pApp.Structures[p];
                            if (pStruct == null || pStruct.Element == null) continue;

                            bool alreadyHas = structList.Exists(existing => existing != null && existing.Element == pStruct.Element);
                            if (!alreadyHas)
                            {
                                var addedStruct = new SlimeAppearanceStructure(pStruct);
                                if (pStruct.DefaultMaterials != null && pStruct.DefaultMaterials.Length > 0)
                                {
                                    addedStruct.DefaultMaterials = pStruct.DefaultMaterials;
                                }
                                structList.Add(addedStruct);
                            }
                        }
                        structs = structList.ToArray();
                    }
                }

                custom.Structures = structs;
            }

            return custom;
        }

        public void RefreshAppearanceNow()
        {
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

            SlimeDefinitions defs = GameContext.Instance.SlimeDefinitions;
            SlimeDefinition d1 = defs.GetSlimeByIdentifiableId(base1Id);
            var app = GetComponent<SlimeAppearanceApplicator>();

            if (app != null && d1 != null)
            {
                if (base2Id == Identifiable.Id.NONE)
                {
                    SlimeAppearance chosen1 = GetActiveAppearance(d1);
                    if (chosen1 != null)
                    {
                        app.SlimeDefinition = d1;
                        app.Appearance = chosen1;
                        app.ApplyAppearance();
                    }
                }
                else
                {
                    SlimeDefinition d2 = defs.GetSlimeByIdentifiableId(base2Id);
                    SlimeDefinition vLargo = defs.GetLargoByBaseSlimes(d1, d2);
                    if (vLargo != null)
                    {
                        SlimeAppearance contrastApp = GetContrastAppearance(d1, d2, vLargo);
                        app.SlimeDefinition = vLargo;
                        app.Appearance = contrastApp;
                        app.ApplyAppearance();
                    }
                }
            }

            // Если один из родителей Фосфорный — добавляем крылья/антенки (если их нет) и красим ушки/хвост в активный фосфорный стиль
            if (base2Id != Identifiable.Id.NONE && (base1Id == Identifiable.Id.PHOSPHOR_SLIME || base2Id == Identifiable.Id.PHOSPHOR_SLIME))
            {
                SlimeDefinition phosphorDef = defs.GetSlimeByIdentifiableId(Identifiable.Id.PHOSPHOR_SLIME);
                SlimeAppearance phosphorApp = phosphorDef != null ? GetActiveAppearance(phosphorDef) : null;
                Material phosphorMat = (phosphorApp != null && phosphorApp.Structures != null && phosphorApp.Structures.Length > 0 &&
                                        phosphorApp.Structures[0].DefaultMaterials != null && phosphorApp.Structures[0].DefaultMaterials.Length > 0)
                                        ? phosphorApp.Structures[0].DefaultMaterials[0] : null;

                bool hasWings = false;
                foreach (var r in GetComponentsInChildren<Renderer>(true))
                {
                    if (r == null) continue;
                    string n = r.gameObject.name.ToLower();
                    string mn = "";
                    if (r is SkinnedMeshRenderer smr && smr.sharedMesh != null) mn = smr.sharedMesh.name.ToLower();
                    else if (r.GetComponent<MeshFilter>() != null && r.GetComponent<MeshFilter>().sharedMesh != null) mn = r.GetComponent<MeshFilter>().sharedMesh.name.ToLower();

                    if (n.Contains("wing") || mn.Contains("wing") || n.Contains("ant") || mn.Contains("ant"))
                    {
                        hasWings = true;
                    }

                    if (phosphorMat != null && (n.Contains("ear") || mn.Contains("ear") || n.Contains("tail") || mn.Contains("tail")))
                    {
                        r.sharedMaterial = phosphorMat;
                    }
                }

                if (!hasWings && transform.Find("CustomPhosphorParts") == null)
                {
                    GameObject pPrefab = GameContext.Instance.LookupDirector.GetPrefab(Identifiable.Id.PHOSPHOR_SLIME);
                    if (pPrefab != null && phosphorDef != null)
                    {
                        GameObject tempPhosphor = UnityEngine.Object.Instantiate(pPrefab);
                        var pAppComp = tempPhosphor.GetComponent<SlimeAppearanceApplicator>();
                        if (pAppComp != null)
                        {
                            pAppComp.SlimeDefinition = phosphorDef;
                            pAppComp.Appearance = phosphorApp;
                            pAppComp.ApplyAppearance();
                        }

                        GameObject holder = new GameObject("CustomPhosphorParts");
                        holder.transform.SetParent(transform, false);
                        holder.transform.localPosition = Vector3.zero;
                        holder.transform.localRotation = Quaternion.identity;
                        holder.transform.localScale = Vector3.one;

                        foreach (var r in tempPhosphor.GetComponentsInChildren<Renderer>(true))
                        {
                            if (r == null) continue;
                            string n = r.gameObject.name.ToLower();
                            string mn = "";
                            if (r is SkinnedMeshRenderer smr && smr.sharedMesh != null) mn = smr.sharedMesh.name.ToLower();
                            else if (r.GetComponent<MeshFilter>() != null && r.GetComponent<MeshFilter>().sharedMesh != null) mn = r.GetComponent<MeshFilter>().sharedMesh.name.ToLower();

                            if (n.Contains("wing") || mn.Contains("wing") || n.Contains("ant") || mn.Contains("ant"))
                            {
                                GameObject partCopy = UnityEngine.Object.Instantiate(r.gameObject, holder.transform, true);
                                partCopy.transform.position = transform.TransformPoint(tempPhosphor.transform.InverseTransformPoint(r.transform.position));
                                partCopy.transform.rotation = transform.rotation * (Quaternion.Inverse(tempPhosphor.transform.rotation) * r.transform.rotation);
                                partCopy.transform.localScale = r.transform.lossyScale;
                            }
                        }

                        UnityEngine.Object.Destroy(tempPhosphor);
                    }
                }
            }

            foreach (var r in GetComponentsInChildren<Renderer>(true))
            {
                if (r != null) r.enabled = true;
            }
        }

        private IEnumerator ApplyOnceRoutine()
        {
            yield return null;
            if (this == null) yield break;
            RefreshAppearanceNow();
        }
    }

    // Автоматически обновляем внешность всех живых Чистых и Продвинутых ларго при переключении Тайного стиля на ранчо
    [HarmonyPatch(typeof(SlimeAppearanceDirector), "UpdateChosenSlimeAppearance")]
    public static class SecretStyleLiveUpdatePatch
    {
        public static void Postfix()
        {
            var allFixers = UnityEngine.Object.FindObjectsOfType<SelfLargoFixer>();
            for (int i = 0; i < allFixers.Length; i++)
            {
                if (allFixers[i] != null)
                {
                    allFixers[i].RefreshAppearanceNow();
                }
            }
        }
    }

    [HarmonyPatch(typeof(SlimeDiet), "RefreshEatMap")]
    public static class CustomLargoDietPatch
    {
        private static bool inProgress = false;

        public static void Postfix(SlimeDiet __instance, SlimeDefinition definition)
        {
            if (inProgress || __instance == null || definition == null) return;
            inProgress = true;
            try
            {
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
            finally
            {
                inProgress = false;
            }
        }
    }

    [HarmonyPatch]
    public static class NativeDoublePlortPatch
    {
        static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(SlimeEat), "ProduceAfterDelay");
        }

        static void Prefix(SlimeEat __instance, ref int count)
        {
            if (__instance != null && __instance.slimeDefinition != null)
            {
                Identifiable.Id slimeId = __instance.slimeDefinition.IdentifiableId;
                if (Main.ReverseCleanMap.ContainsKey(slimeId) || Main.AdvParentsMap.ContainsKey(slimeId))
                {
                    count *= 2;
                }
            }
        }
    }
}
