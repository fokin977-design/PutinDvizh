using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace PutinDvizh
{
    // World state: whether the Strategist has been defeated in this world.
    public class PDWorld : ModSystem
    {
        public bool downedStrategist;

        public override void OnWorldLoad()
        {
            downedStrategist = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (downedStrategist)
            {
                tag["downedStrategist"] = true;
            }
        }

        public override void LoadWorldData(TagCompound tag)
        {
            downedStrategist = tag.ContainsKey("downedStrategist");
        }
    }
}
