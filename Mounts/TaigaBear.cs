using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using PutinDvizh.Buffs;

namespace PutinDvizh.Mounts
{
    // Rideable bear: strong ground mount with a high dash, no flight.
    // Frames are stacked vertically in the texture (4 run frames, looped).
    public class TaigaBear : ModMount
    {
        public override void SetStaticDefaults()
        {
            MountData.jumpHeight = 7;
            MountData.acceleration = 0.16f;
            MountData.jumpSpeed = 8.6f;
            MountData.dashSpeed = 9f;
            MountData.constantJump = true;   // hold jump to keep hopping
            MountData.heightBoost = 22;
            MountData.fallDamage = 0.6f;     // bear absorbs part of falls
            MountData.runSpeed = 8.5f;
            MountData.blockExtraJumps = true;
            MountData.fatigueMax = 0;        // pure ground mount, no flight
            MountData.buff = ModContent.BuffType<TaigaBearMount>();

            MountData.totalFrames = 4;
            // How high the player sits on the bear for each frame.
            MountData.playerYOffsets = new int[] { 12, 10, 8, 10 };
            MountData.xOffset = -8;
            MountData.yOffset = -6;
            MountData.playerHeadOffset = 24;

            // Idle: single frame; run: all 4 frames looped.
            MountData.idleFrameCount = 1;
            MountData.idleFrameDelay = 20;
            MountData.idleFrameStart = 0;
            MountData.runFrameCount = 4;
            MountData.runFrameDelay = 7;
            MountData.runFrameStart = 0;

            if (!Main.dedServ)
            {
                MountData.textureWidth = MountData.backTexture.Value.Width;
                MountData.textureHeight = MountData.backTexture.Value.Height;
            }
        }
    }
}
