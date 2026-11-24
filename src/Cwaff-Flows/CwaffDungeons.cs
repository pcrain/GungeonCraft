namespace CwaffingTheGungy;

public class CwaffDungeons
{
    public string internalName                     = null;
    public string floorName                        = null;
    public string floorMusic                       = null;
    public int    loopPoint                        = -1;
    public int    rewindAmount                     = -1;

    public static Dictionary<string, CwaffDungeons> Flows = new();

    public static CwaffDungeons Register(string internalName, string floorName, string floorMusic = null, int loopPoint = -1, int rewindAmount = -1)
    {
        if (Flows.ContainsKey(internalName))
            return Flows[internalName]; // already registered

        Flows[internalName] = new CwaffDungeons() {
            internalName          = internalName,
            floorName             = floorName,
            floorMusic            = floorMusic,
            loopPoint             = loopPoint,
            rewindAmount          = rewindAmount,
        };
        return Flows[internalName];
    }

    public static Dungeon GetOrLoadByName_Orig(string name)
    {
        AssetBundle assetBundle = ResourceManager.LoadAssetBundle("dungeons/" + name.ToLower());
        return assetBundle.LoadAsset<GameObject>(name).GetComponent<Dungeon>();
    }

    //HACK: temporary workaround for Modular ResetForNewFloor() hook conflict
    internal static string _LastCustomMusic = null;
    internal static uint _LastCustomMusicId = 0;
    internal static void PlayCustomFloorMusicDelayed(float delay = 0.0f)
    {
        GameManager.Instance.DungeonMusicController.StartCoroutine(PlayCustomFloorMusicDelayedCR(delay));
        IEnumerator PlayCustomFloorMusicDelayedCR(float delay = 0.0f)
        {
            yield return new WaitForSeconds(delay);
            PlayCustomFloorMusic();
        }
    }

    //HACK: uncomment once Modular bug is fixed
    // [HarmonyPatch(typeof(DungeonFloorMusicController), nameof(DungeonFloorMusicController.ResetForNewFloor))]
    // private static class ForceCustomMusicPatch
    // { private static void Postfix(Dungeon d) => PlayCustomFloorMusic(d); }

    private static bool IsMusicPlaying(uint id)
    {
        return AkSoundEngine.GetSourcePlayPosition(id, out int pos) == AKRESULT.AK_Success;
    }

    internal static void PlayCustomFloorMusic()
    {
        Dungeon d = GameManager.Instance.Dungeon;
        foreach (CwaffDungeons cd in Flows.Values)
        {
            if (d.DungeonFloorName != cd.floorName)
                continue;
            if (!string.IsNullOrEmpty(cd.floorMusic) && (cd.floorMusic != _LastCustomMusic || !IsMusicPlaying(_LastCustomMusicId)))
                _LastCustomMusicId = GameManager.Instance.DungeonMusicController.LoopMusic(
                    musicName: cd.floorMusic, loopPoint: cd.loopPoint, rewindAmount: cd.rewindAmount);
            _LastCustomMusic = cd.floorMusic;
            return;
        }
        _LastCustomMusic = null;
    }
}
