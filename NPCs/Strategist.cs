using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using PutinDvizh.Items.Boss;

namespace PutinDvizh.NPCs
{
    // The Supreme Strategist — a mid-tier boss.
    // Cycle: hover above the player -> telegraph (dust) -> dash x3 -> volley of
    // homing daggers. Below half health he speeds up and fires bigger volleys.
    [AutoloadBossHead]
    public class Strategist : ModNPC
    {
        // ai[0] = state timer, ai[1] = state, ai[2] = dash counter / volley shots, ai[3] = phase flag
        private const int StateSpawn = 0, StateHover = 1, StateTelegraph = 2, StateDash = 3, StateVolley = 4;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 56;
            NPC.height = 92;
            NPC.damage = 45;
            NPC.defense = 12;
            NPC.lifeMax = 5200;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.value = Item.sellPrice(gold: 6);
            NPC.npcSlots = 6f;
            if (!Main.dedServ)
            {
                Music = MusicID.Boss3;
            }
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Events.Rain,
                new FlavorTextBestiaryInfoElement("Mods.PutinDvizh.Bestiary.Strategist")
            });
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SpecialFolder>(), 1));
            npcLoot.Add(ItemDropRule.Common(ItemID.GreaterHealingPotion, 1, 5, 12));
        }

        public override void OnKill()
        {
            ModContent.GetInstance<PDWorld>().downedStrategist = true;
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                ChatHelper.BroadcastChatMessage(
                    NetworkText.FromKey("Mods.PutinDvizh.Boss.StrategistDefeatMessage"),
                    new Color(175, 75, 255));
            }
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];
            if (player.dead || !player.active)
            {
                NPC.TargetClosest(false);
                player = Main.player[NPC.target];
                if (player.dead || !player.active)
                {
                    // Everyone is dead: fly off and despawn.
                    NPC.velocity.Y -= 0.05f;
                    NPC.EncourageDespawn(60);
                    return;
                }
            }

            // Phase 2 transition.
            if (NPC.ai[3] == 0f && NPC.life < NPC.lifeMax * 0.5f)
            {
                NPC.ai[3] = 1f;
                NPC.defense = 16;
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    ChatHelper.BroadcastChatMessage(
                        NetworkText.FromKey("Mods.PutinDvizh.Boss.StrategistPhase2Message"),
                        new Color(255, 100, 100));
                }
            }

            bool phase2 = NPC.ai[3] == 1f;
            float dashSpeed = phase2 ? 20f : 16f;
            int telegraphTime = phase2 ? 18 : 26;
            int volleyShots = phase2 ? 6 : 4;

            NPC.ai[0]++;

            switch ((int)NPC.ai[1])
            {
                case StateSpawn:
                    NPC.velocity *= 0.9f;
                    if (NPC.ai[0] >= 90f)
                    {
                        NPC.ai[1] = StateHover;
                        NPC.ai[0] = 0f;
                    }
                    break;

                case StateHover:
                    {
                        Vector2 target = player.Center + new Vector2(0f, -260f);
                        Vector2 to = target - NPC.Center;
                        if (to.Length() > 10f)
                        {
                            to.Normalize();
                            to *= 8f;
                        }
                        NPC.velocity = (NPC.velocity * 14f + to) / 15f;
                        NPC.ai[0] += phase2 ? 1f : 0f; // phase 2 acts sooner
                        if (NPC.ai[0] >= 90f)
                        {
                            NPC.ai[1] = StateTelegraph;
                            NPC.ai[0] = 0f;
                        }
                    }
                    break;

                case StateTelegraph:
                    NPC.velocity *= 0.86f;
                    for (int i = 0; i < 3; i++)
                    {
                        Vector2 pos = NPC.Center + Main.rand.NextVector2Circular(NPC.width * 0.6f, NPC.height * 0.6f);
                        Dust dust = Dust.NewDustDirect(pos, 1, 1, DustID.Smoke, 0f, 0f, 100, Color.Gray, 1.3f);
                        dust.noGravity = true;
                        dust.velocity *= 0.3f;
                    }
                    if (NPC.ai[0] >= telegraphTime)
                    {
                        Vector2 dashDir = player.Center - NPC.Center;
                        dashDir.SafeNormalize(Vector2.UnitX);
                        NPC.velocity = dashDir * dashSpeed;
                        NPC.ai[1] = StateDash;
                        NPC.ai[0] = 0f;
                        SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
                    }
                    break;

                case StateDash:
                    if (NPC.ai[0] >= 40f)
                    {
                        NPC.ai[2]++;
                        if (NPC.ai[2] >= 3f)
                        {
                            NPC.ai[2] = 0f;
                            NPC.ai[1] = StateVolley;
                        }
                        else
                        {
                            NPC.ai[1] = StateTelegraph;
                        }
                        NPC.ai[0] = 0f;
                    }
                    break;

                case StateVolley:
                    {
                        Vector2 target = player.Center + new Vector2(0f, -220f);
                        Vector2 to = target - NPC.Center;
                        if (to.Length() > 10f)
                        {
                            to.Normalize();
                            to *= 4f;
                        }
                        NPC.velocity = (NPC.velocity * 14f + to) / 15f;

                        int shootInterval = 18;
                        if (NPC.ai[0] % shootInterval == 0f)
                        {
                            Vector2 baseDir = player.Center - NPC.Center;
                            baseDir.SafeNormalize(Vector2.UnitY);
                            for (int i = -1; i <= 1; i++)
                            {
                                Vector2 vel = baseDir.RotatedBy(MathHelper.ToRadians(i * 10f)) * 11f;
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel,
                                        ProjectileID.MagicDagger, NPC.damage / 3, 1f, Main.myPlayer);
                                }
                            }
                            SoundEngine.PlaySound(SoundID.Item18, NPC.Center);
                            NPC.ai[2]++;
                        }
                        if (NPC.ai[2] >= volleyShots)
                        {
                            NPC.ai[2] = 0f;
                            NPC.ai[1] = StateHover;
                            NPC.ai[0] = 0f;
                        }
                    }
                    break;
            }

            NPC.rotation = 0f;
            NPC.spriteDirection = NPC.direction = player.Center.X > NPC.Center.X ? 1 : -1;
        }
    }
}
