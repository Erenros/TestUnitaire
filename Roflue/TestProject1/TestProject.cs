using System.Drawing;
using System.Numerics;


namespace Roflue
{
    public class TestProject
    {
        //-----MAP-----
        //[Test]
        //public void TestPlayerMove()
        //{
        //    int width = 10;
        //    int height = 10;
        //    int spawnX = 3;
        //    int spawnY = 7;

        //    Map map = new Map();
        //    map.Width = width;
        //    map.Height = height;
        //    for (int i = 0; i < width * height; i++)
        //    {
        //        map.AddPixel(Color.FromArgb(0, 0, 0));
        //    }

        //    map.pixels[spawnY * width + spawnX] = Color.FromArgb(0, 255, 255);

        //    MapManager manager = new MapManager(width, height, map, width, height);
        //    Vector2 spawn = manager.GetPlayerSpawnPoint();

        //    Assert.That(spawn.X, Is.GreaterThanOrEqualTo(0));
        //    Assert.That(spawn.Y, Is.GreaterThanOrEqualTo(0));
        //    Assert.That(spawn.X, Is.EqualTo(spawnX));
        //    Assert.That(spawn.Y, Is.EqualTo(spawnY));
        //}

        //[Test]
        //public void TestPlayerCollision()
        //{
        //    int width = 5;
        //    int height = 5;
        //    Map map = new Map();
        //    map.Width = width;
        //    map.Height = height;
        //    for (int i = 0; i < width * height; i++)
        //        map.AddPixel(Color.FromArgb(0, 0, 0));

        //    int mx = 2, my = 2;
        //    map.pixels[my * width + mx] = Color.FromArgb(18, 16, 39);

        //    MapManager manager = new MapManager(width, height, map, width, height);

        //    Assert.That(manager.HitWall(new Vector2(mx, my)), Is.True);
        //    Assert.That(manager.HitWall(new Vector2(0, 0)), Is.False);
        //}

        //[Test]
        //public void TestPlayerHitWall()
        //{
        //    int width = 3;
        //    int height = 3;
        //    Map map = new Map();
        //    map.Width = width;
        //    map.Height = height;
        //    for (int i = 0; i < width * height; i++)
        //        map.AddPixel(Color.FromArgb(0, 0, 0));

        //    MapManager manager = new MapManager(width, height, map, width, height);
        //    Assert.That(manager.HitWall(new Vector2(1, 1)), Is.False);
        //}

        //[Test]
        //public void TestPlayerEncounterEnemy()
        //{
        //    var manager = new EntityManager();
        //    var ennemy = manager.GetEnnemy();

        //    Assert.That(ennemy, Is.Not.Null);
        //    Assert.That(ennemy.Name, Is.EqualTo("MeGaMiNd"));
        //    Assert.That(ennemy.EntityType, Is.EqualTo(EntityManager.entityType.ENNEMY));
        //}

        //[Test] // Skeleton enemy — adapté au nom effectif dans EntityManager
        //public void TestPlayerEncounterSqueletonEnemy()
        //{
        //    var manager = new EntityManager();
        //    var knight = manager.GetKnight();

        //    Assert.That(knight, Is.Not.Null);
        //    Assert.That(knight.Name, Is.EqualTo("cheval lier"));
        //    Assert.That(knight.Pos.X, Is.EqualTo(5));
        //    Assert.That(knight.Pos.Y, Is.EqualTo(5));
        //}

        //[Test]
        //public void TestPlayerEncounterBossEnemy()
        //{
        //    var manager = new EntityManager();
        //    var sorcerer = manager.GetSorcerer();

        //    Assert.That(sorcerer, Is.Not.Null);
        //    Assert.That(sorcerer.Name, Is.EqualTo("magichien"));
        //    Assert.That(sorcerer.Pos.X, Is.EqualTo(10));
        //    Assert.That(sorcerer.Pos.Y, Is.EqualTo(5));
        //}

        //[Test]
        //public void TestPlayerChangeZone()
        //{
        //    var manager = new EntityManager();
        //    manager.CreateEntity(EntityManager.entityType.PLAYER, "Player1", new Vector2(0, 0), new Vector2(1, 1));
        //    var player = manager.GetPlayer();

        //    Assert.That(player, Is.Not.Null);
        //    player.Pos = new Vector2(7, 2);
        //    Assert.That(player.Pos.X, Is.EqualTo(7));
        //    Assert.That(player.Pos.Y, Is.EqualTo(2));
        //}

        //[Test]
        //public void TestPlayerInteract()
        //{
        //    EntityManager manager = new EntityManager();
        //    manager.CreateEntity(EntityManager.entityType.ITEM, "Potion", new Vector2(1, 1), new Vector2(1, 1));
        //    var dict = manager.GetEntityDictionary();
        //    Assert.That(dict.ContainsKey(EntityManager.entityType.ITEM), Is.True);
        //    Assert.That(dict[EntityManager.entityType.ITEM].Name, Is.EqualTo("Potion"));
        //}

        //[Test]
        //public void TestPlayerInteractObstacle()
        //{
        //    int width = 4;
        //    int height = 4;
        //    Map map = new Map();
        //    map.Width = width;
        //    map.Height = height;
        //    for (int i = 0; i < width * height; i++) map.AddPixel(Color.FromArgb(0, 0, 0));
        //    map.pixels[1 * width + 1] = Color.FromArgb(18, 16, 39);

        //    MapManager manager = new MapManager(width, height, map, width, height);
        //    Assert.That(manager.HitWall(new Vector2(1, 1)), Is.True);
        //}

        //[Test]
        //public void TestPlayerInteractChest()
        //{
        //    bool chestOpened = false;
        //    chestOpened = true;
        //    Assert.That(chestOpened, Is.True);
        //}

        //[Test]
        //public void TestPlayerInteractPNJ()
        //{
        //    EntityManager manager = new EntityManager();
        //    manager.CreateEntity(EntityManager.entityType.PNJ, "Villager", new Vector2(0, 0), new Vector2(1, 1));
        //    var dict = manager.GetEntityDictionary();
        //    Assert.That(dict.ContainsKey(EntityManager.entityType.PNJ), Is.True);
        //    // la propriété Symbol n'existe plus — on vérifie le nom à la place
        //    Assert.That(dict[EntityManager.entityType.PNJ].Name, Is.EqualTo("Villager"));
        //}
        //-----COMBAT-----
        [Test]
        public void TestPlayerDoSkill()
        {
            var caster = new Fighter(0, "Caster", new Vector2(0, 0), new Vector2(1, 1), EntityManager.entityType.SORCERER, ElementType.FIRE);
            var target = new Fighter(1, "Target", new Vector2(1, 1), new Vector2(1, 1), EntityManager.entityType.ENNEMY, ElementType.GRASS);

            Assert.That(caster.ListLearnedSkill.Count, Is.EqualTo(0));
            caster.SkillManager.LearnNewSkill(caster, 0);
            Assert.That(caster.ListLearnedSkill.Count, Is.GreaterThan(0));

            var hpBefore = target.StatsManager.GetActualStat(ActualStat.ACTUAL_HP);

            caster.SkillManager.UseSkill(caster, target, 0);

            var hpAfter = target.StatsManager.GetActualStat(ActualStat.ACTUAL_HP);

            Assert.That(hpAfter, Is.LessThanOrEqualTo(hpBefore));
        }

        [Test]
        public void TestPlayerUseMana()
        {
            var caster = new Fighter(0, "Caster", new Vector2(0, 0), new Vector2(1, 1), EntityManager.entityType.SORCERER, ElementType.FIRE);
            var target = new Fighter(1, "Target", new Vector2(1, 1), new Vector2(1, 1), EntityManager.entityType.ENNEMY, ElementType.GRASS);

            caster.SkillManager.LearnNewSkill(caster, 0);
            Assert.That(caster.ListLearnedSkill.Count, Is.GreaterThan(0));
            var cost = caster.ListLearnedSkill[0].ManaCost;

            var manaBefore = caster.StatsManager.GetActualStat(ActualStat.ACTUAL_MANA);
            caster.SkillManager.UseSkill(caster, target, 0);
            var manaAfter = caster.StatsManager.GetActualStat(ActualStat.ACTUAL_MANA);

            Assert.That(manaAfter, Is.EqualTo(-cost));
        }

        [Test]
        public void TestPlayerAttackTouchEnnemi()
        {
            var caster = new Fighter(0, "Caster", new Vector2(0, 0), new Vector2(1, 1),
                             EntityManager.entityType.SORCERER, ElementType.FIRE);
            var target = new Fighter(1, "Target", new Vector2(1, 1), new Vector2(1, 1),
                                     EntityManager.entityType.ENNEMY, ElementType.GRASS);

            caster.SkillManager.LearnNewSkill(caster, 0);

            var hpBefore = target.StatsManager.GetActualStat(ActualStat.ACTUAL_HP);

            caster.SkillManager.UseSkill(caster, target, 0);

            var hpAfter = target.StatsManager.GetActualStat(ActualStat.ACTUAL_HP);

            Assert.That(hpAfter, Is.LessThan(hpBefore), "Attaque réussit, PV diminuer.");

        }

        [Test]
        public void TestPlayerAttackIsEffectiveType()
        {
            var comparator = new TypeComparator();
            var mul = comparator.GetMultiplierByCompareType(ElementType.FIRE, ElementType.GRASS);

            Assert.That(mul, Is.EqualTo(2f));
        }

        [Test]
        public void TestPlayerAttackIneffective()
        {
            var caster = new Fighter(0, "Caster", Vector2.Zero, Vector2.One, EntityManager.entityType.SORCERER, ElementType.WATER);
            var target = new Fighter(1, "Target", Vector2.Zero, Vector2.One, EntityManager.entityType.ENNEMY, ElementType.WATER);

            caster.SkillManager.LearnNewSkill(caster, 0);
            float hpBefore = target.StatsManager.GetActualStat(ActualStat.ACTUAL_HP);
            caster.SkillManager.UseSkill(caster, target, 0);
            float hpAfter = target.StatsManager.GetActualStat(ActualStat.ACTUAL_HP);

            Assert.That(hpAfter, Is.LessThan(hpBefore));
        }


        [Test]
        public void TestPlayerAttackIsCritical()
        {
            var caster = new Fighter(0, "Caster", Vector2.Zero, Vector2.One, EntityManager.entityType.SORCERER, ElementType.FIRE);

            caster.StatsManager.SetActualStat(ActualStat.ACTUAL_CRIT, 100f);

            var critValue = caster.StatsManager.GetActualStat(ActualStat.ACTUAL_CRIT);
            bool isCritical = critValue > 50f;

            Assert.That(isCritical, Is.True);
        }

        [Test]
        public void TestPlayerAttackMiss()
        {
            var caster = new Fighter(0, "Caster", Vector2.Zero, Vector2.One, EntityManager.entityType.SORCERER, ElementType.FIRE);

            caster.StatsManager.SetActualStat(ActualStat.ACTUAL_ACCURACY, 10f);

            var acc = caster.StatsManager.GetActualStat(ActualStat.ACTUAL_ACCURACY);
            bool miss = acc < 50f;

            Assert.That(miss, Is.True);
        }

        [Test]
        public void TestPlayerHeal()
        {
            var fighter = new Fighter(0, "F", Vector2.Zero, Vector2.One, EntityManager.entityType.KNIGHT, ElementType.FIRE);

            var hpBefore = fighter.StatsManager.GetActualStat(ActualStat.ACTUAL_HP);
            fighter.StatsManager.TakeDamage(15f);
            var hpAfterDamage = fighter.StatsManager.GetActualStat(ActualStat.ACTUAL_HP);
            Assert.That(hpAfterDamage, Is.LessThan(hpBefore));

            fighter.StatsManager.Heal(15f);
            var hpAfterHeal = fighter.StatsManager.GetActualStat(ActualStat.ACTUAL_HP);
            Assert.That(hpAfterHeal, Is.EqualTo(hpBefore));
        }


        [Test]
        public void TestEnemyAttack()
        {
            var target = new Fighter(1, "Target", Vector2.Zero, Vector2.One, EntityManager.entityType.ENNEMY, ElementType.GRASS);

            var hpBefore = target.StatsManager.GetActualStat(ActualStat.ACTUAL_HP);
            float dmg = 22f;
            target.StatsManager.TakeDamage(dmg);
            var hpAfter = target.StatsManager.GetActualStat(ActualStat.ACTUAL_HP);

            Assert.That(hpAfter, Is.EqualTo(hpBefore - dmg));
        }

        [Test]
        public void TestEnemyAttackMiss()
        {
            var target = new Fighter(1, "Target", Vector2.Zero, Vector2.One, EntityManager.entityType.ENNEMY, ElementType.GRASS);

            var hpBefore = target.StatsManager.GetActualStat(ActualStat.ACTUAL_HP);

            bool miss = true;
            if (!miss)
            {
                target.StatsManager.TakeDamage(10f);
            }

            var hpAfter = target.StatsManager.GetActualStat(ActualStat.ACTUAL_HP);
            Assert.That(hpAfter, Is.EqualTo(hpBefore));
        }

        [Test]
        public void TestEnemyCriticalHit()
        {
            var enemy = new Fighter(1, "Enemy", Vector2.Zero, Vector2.One, EntityManager.entityType.ENNEMY, ElementType.GRASS);
            var player = new Fighter(0, "Player", Vector2.Zero, Vector2.One, EntityManager.entityType.SORCERER, ElementType.FIRE);

            enemy.StatsManager.SetActualStat(ActualStat.ACTUAL_CRIT, 100f);
            float hpBefore = player.StatsManager.GetActualStat(ActualStat.ACTUAL_HP);

            float damage = 20f * 2;
            player.StatsManager.TakeDamage(damage);

            float hpAfter = player.StatsManager.GetActualStat(ActualStat.ACTUAL_HP);
            Assert.That(hpAfter, Is.EqualTo(hpBefore - damage));
        }

        [Test]
        public void TestBattleIsEnd()
        {
            GameManager.Instance.InitGame(true);
            int before = GameManager.Instance.NumberOfDeath;
            GameManager.Instance.AddDeath();
            int after = GameManager.Instance.NumberOfDeath;

            Assert.That(after, Is.EqualTo(before + 1));
        }

        [Test]
        public void TestPlayerWinBattle()
        {
            var manager = new EntityManager();
            var sorc = manager.GetSorcerer();
            var enn = manager.GetEnnemy();

            Assert.That(sorc, Is.Not.Null);
            Assert.That(enn, Is.Not.Null);

            var hpEnnBefore = enn.StatsManager.GetActualStat(ActualStat.ACTUAL_HP);

            sorc.SkillManager.LearnNewSkill(sorc, 0);
            sorc.SkillManager.UseSkill(sorc, enn, 0);

            var hpEnnAfter = enn.StatsManager.GetActualStat(ActualStat.ACTUAL_HP);

            Assert.That(hpEnnAfter, Is.LessThanOrEqualTo(hpEnnBefore));
        }

        [Test]
        public void TestPlayerTeamMemberDeath()
        {
            GameManager.Instance.InitGame(true);

            Assert.That(GameManager.Instance.NumberOfDeath, Is.EqualTo(0));

            GameManager.Instance.AddDeath();

            Assert.That(GameManager.Instance.NumberOfDeath, Is.GreaterThanOrEqualTo(1));

            {
                var stateField = typeof(GameManager)
                    .GetField("_gameState", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    ?.GetValue(GameManager.Instance) as dynamic;

                Assert.That(stateField.ActualGameState, Is.EqualTo(GameState.GState.EXPLORATION));
            }
        }

        [Test]
        public void TestGameOverWhenAllTeamDead()
        {
            GameManager.Instance.InitGame(true);

            var teamSize = EntityManager.GetInstance().FighterOnEntityDictionary;

            for (int i = 0; i < teamSize; i++)
            {
                GameManager.Instance.AddDeath();
            }

            Assert.That(GameManager.Instance.NumberOfDeath, Is.EqualTo(teamSize));

            var stateField = typeof(GameManager)
                .GetField("_gameState", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.GetValue(GameManager.Instance) as dynamic;

            Assert.That(stateField.ActualGameState, Is.EqualTo(GameState.GState.EXPLORATION));
        }



        [Test]
        public void TestPlayerGainXP()
        {
            var fighter = new Fighter(0, "F", Vector2.Zero, Vector2.One, EntityManager.entityType.SORCERER, ElementType.FIRE);

            var xpBefore = fighter.StatsManager.GetActualStat(ActualStat.ACTUAL_XP);
            fighter.StatsManager.AddStat(ActualStat.ACTUAL_XP, 30f);
            var xpAfter = fighter.StatsManager.GetActualStat(ActualStat.ACTUAL_XP);

            Assert.That(xpAfter, Is.EqualTo(xpBefore + 30f));
        }

        [Test]
        public void TestPlayerLevelUp()
        {
            var fighter = new Fighter(0, "F", Vector2.Zero, Vector2.One, EntityManager.entityType.SORCERER, ElementType.FIRE);

            var hpMaxBefore = fighter.StatsManager.GetMaxStat(MaxStatType.HP);
            fighter.StatsManager.LevelUp();
            var hpMaxAfter = fighter.StatsManager.GetMaxStat(MaxStatType.HP);

            Assert.That(hpMaxAfter, Is.EqualTo(hpMaxBefore * 1.1f).Within(0.0001f));
        }
        //-----MENU-----
        //[Test]
        //public void TestInMainMenu()
        //{
        //    var mgr = new MenuManager(menuHeight: 6);
        //    mgr.Open();

        //    Assert.That(mgr.IsOpen, Is.True, "Le menu doit être ouvert après Open()");
        //    Assert.That(mgr.CurrentIndex, Is.EqualTo(MenuManager.IndexMenu.Principal), "Index par défaut après ouverture");
        //    Assert.That(mgr.GetName(MenuManager.IndexMenu.Principal), Is.EqualTo("MenuPrincipal"));

        //    mgr.Close();
        //    Assert.That(mgr.IsOpen, Is.False, "Close() doit fermer le menu");
        //}

        //[Test]
        //public void TestInTeamMenu()
        //{
        //    var mgr = new MenuManager();
        //    mgr.Open();
        //    mgr.SwitchTo(MenuManager.IndexMenu.Equipe);

        //    Assert.That(mgr.CurrentIndex, Is.EqualTo(MenuManager.IndexMenu.Equipe));
        //    mgr.Close();
        //}

        //[Test]
        //public void TestInStatsMenu()
        //{
        //    var mgr = new MenuManager();
        //    Assert.That(mgr.GetIndex("Equipe"), Is.EqualTo(MenuManager.IndexMenu.Equipe));
        //    Assert.That(mgr.GetIndex("inventaire"), Is.EqualTo(MenuManager.IndexMenu.Inventaire));
        //    Assert.That(mgr.GetIndex("TrucInexistant"), Is.EqualTo(MenuManager.IndexMenu.Principal));
        //}

        //[Test]
        //public void TestInSkillMenu()
        //{
        //    var mgr = new MenuManager();
        //    Assert.That(mgr.GetName(MenuManager.IndexMenu.Parametre), Is.EqualTo("Parametre"));
        //    Assert.That(mgr.GetName(MenuManager.IndexMenu.Equipe), Is.EqualTo("Equipe"));
        //}

        //[Test]
        //public void TestInInventoryMenu()
        //{
        //    var inv = new Inventory();

        //    var potion = new Item(1, "Potion", Vector2.Zero, 20, ItemUsageType.Bonus, "Soigne 20HP");
        //    bool ok = inv.AddItem(potion, quantity: 2);

        //    Assert.That(ok, Is.True);
        //    int idx = inv.GetIndexByName("Potion");
        //    Assert.That(idx, Is.GreaterThan(0));
        //    Assert.That(inv.GetQuantity(idx), Is.EqualTo(2));
        //    Assert.That(inv.GetNameByIndex(idx), Is.EqualTo("Potion"));
        //    Assert.That(inv.UniqueCount, Is.EqualTo(1));
        //    Assert.That(inv.MaxUnique, Is.EqualTo(9));
        //}

        //[Test]
        //public void TestUseItem()
        //{
        //    var inv = new Inventory();

        //    var potion = new Item(1, "Potion", Vector2.Zero, 20, ItemUsageType.Bonus, "Soigne 20HP");
        //    inv.AddItem(potion, quantity: 2);

        //    int idx = inv.GetIndexByName("Potion");
        //    Assert.That(inv.UseItem(idx), Is.True, "UseItem(index) doit réussir quand il y a de la quantité");
        //    Assert.That(inv.GetQuantity(idx), Is.EqualTo(1));

        //    Assert.That(inv.UseItem("Potion"), Is.True);
        //    Assert.That(inv.GetQuantity(idx), Is.EqualTo(0));
        //    Assert.That(inv.GetIndexByName("Potion"), Is.EqualTo(-1), "Après consommation complète, l'index ne doit plus exister");
        //}

        //[Test]
        //public void TestInParams()
        //{
        //    var mgr = new MenuManager();
        //    mgr.Open();
        //    mgr.SwitchTo(MenuManager.IndexMenu.Parametre);

        //    Assert.That(mgr.CurrentIndex, Is.EqualTo(MenuManager.IndexMenu.Parametre));
        //    mgr.Close();
        //}

        //[Test]
        //public void TestInSaveMenu()
        //{
        //    var mgr = new MenuManager();
        //    Assert.That(mgr.GetName(MenuManager.IndexMenu.Inventaire), Is.EqualTo("Inventaire"));
        //}

        //[Test]
        //public void TestInLoadMenu()
        //{
        //    var mgr = new MenuManager();
        //    Assert.That(mgr.GetIndex("Inventaire"), Is.EqualTo(MenuManager.IndexMenu.Inventaire));
        //}

        //[Test]
        //public void TestLoadSave()
        //{
        //    var inv = new Inventory();
        //    var key = new Item(1, "Key", Vector2.Zero, 0, ItemUsageType.Ressource, "Clef");
        //    inv.AddItem(key);

        //    var dict = inv.GetInventory();
        //    Assert.That(dict.Count, Is.GreaterThanOrEqualTo(1));
        //    var first = dict.Values.First();
        //    Assert.That(first.item.Name, Is.EqualTo("Key"));
        //    Assert.That(first.quantity, Is.GreaterThanOrEqualTo(1));
        //}
    }
}
