namespace CwaffingTheGungy;

// GUIDs for various enemies (notes by NN)
public static class Enemies {
    public static readonly HashSet<string> BulletKinVariants = new(){
        BulletKin, AK47BulletKin, BandanaBulletKin, VeteranBulletKin, TreadnaughtsBulletKin, Minelet,
        Cardinal, Shroomer, AshenBulletKin, MutantBulletKin, FallenBulletKin, HoodedBullet, OfficeBulletKin,
        OfficeBulletteKin, Brollet, WesternBulletKin, PirateBulletKin, ArmoredBulletKin, RedShotgunKin,
        BlueShotgunKin, VeteranShotgunKin, MutantShotgunKin, Executioner, AshenShotgunKin, Shotgrub, Creech,
        WesternShotgunKin, PirateShotgunKin,
    };

    //Bullet Kin & Variants
    public const string BulletKin                     = "01972dee89fc4404a5c408d50007dad5";
    public const string AK47BulletKin                 = "db35531e66ce41cbb81d507a34366dfe";
    public const string BandanaBulletKin              = "88b6b6a93d4b4234a67844ef4728382c";
    public const string VeteranBulletKin              = "70216cae6c1346309d86d4a0b4603045";
    public const string TreadnaughtsBulletKin         = "df7fb62405dc4697b7721862c7b6b3cd";
    public const string Minelet                       = "3cadf10c489b461f9fb8814abc1a09c1";
    public const string Cardinal                      = "8bb5578fba374e8aae8e10b754e61d62";
    public const string Shroomer                      = "e5cffcfabfae489da61062ea20539887";
    public const string AshenBulletKin                = "1a78cfb776f54641b832e92c44021cf2";
    public const string MutantBulletKin               = "d4a9836f8ab14f3fadd0f597438b1f1f";
    public const string FallenBulletKin               = "5f3abc2d561b4b9c9e72b879c6f10c7e";
    public const string HoodedBullet                  = "844657ad68894a4facb1b8e1aef1abf9";
    //public const string Red_caped_bulletKin         = "fa6a7ac20a0e4083a4c2ee0d86f8bbf7";
    public const string OfficeBulletKin               = "906d71ccc1934c02a6f4ff2e9c07c9ec";//ERROR SHELLS BLACKLIST
    public const string OfficeBulletteKin             = "9eba44a0ea6c4ea386ff02286dd0e6bd";//ERROR SHELLS BLACKLIST
    public const string Brollet                       = "05cb719e0178478685dc610f8b3e8bfc"; //ERROR SHELLS BLACKLIST
    public const string WesternBulletKin              = "5861e5a077244905a8c25c2b7b4d6ebb";//ERROR SHELLS BLACKLIST
    public const string PirateBulletKin               = "6f818f482a5c47fd8f38cce101f6566c";//ERROR SHELLS BLACKLIST
    public const string ArmoredBulletKin              = "39e6f47a16ab4c86bec4b12984aece4c";//ERROR SHELLS BLACKLIST
    public const string KeyBulletKin                  = "699cd24270af4cd183d671090d8323a1";
    public const string ChanceBulletKin               = "a446c626b56d4166915a4e29869737fd";
    //public const string Tutorial_bulletKin          = "b08ec82bef6940328c7ecd9ffc6bd16c";
    //Dead/Undead Bullet Kin
    public const string Hollowpoint                   = "4db03291a12144d69fe940d5a01de376";
    public const string Spectre                       = "56f5a0f2c1fc4bc78875aea617ee31ac";//ERROR SHELLS BLACKLIST
    public const string Skullet                       = "336190e29e8a4f75ab7486595b700d4a";
    public const string Skullmet                      = "95ec774b5a75467a9ab05fa230c0c143";
    public const string Gummy                         = "5288e86d20184fa69c91ceb642d31474";
    public const string Spent                         = "249db525a9464e5282d02162c88e0357";
    public const string GummySpent                    = "e21ac9492110493baef6df02a2682a0d"; //ERROR SHELLS BLACKLIST
    //Shotgun Kin & Variants
    public const string RedShotgunKin                 = "128db2f0781141bcb505d8f00f9e4d47";
    public const string BlueShotgunKin                = "b54d89f9e802455cbb2b8a96a31e8259";
    public const string VeteranShotgunKin             = "2752019b770f473193b08b4005dc781f";
    public const string MutantShotgunKin              = "7f665bd7151347e298e4d366f8818284";
    public const string Executioner                   = "b1770e0f1c744d9d887cc16122882b4f";
    public const string AshenShotgunKin               = "1bd8e49f93614e76b140077ff2e33f2b";
    public const string Shotgrub                      = "044a9f39712f456597b9762893fbc19c";
    public const string Creech                        = "37340393f97f41b2822bc02d14654172";
    public const string WesternShotgunKin             = "ddf12a4881eb43cfba04f36dd6377abb"; //ERROR SHELLS BLACKLIST
    public const string PirateShotgunKin              = "86dfc13486ee4f559189de53cfb84107"; //ERROR SHELLS BLACKLIST
    //Blobulonians
    public const string Blobulon                      = "0239c0680f9f467dbe5c4aab7dd1eca6";
    public const string Blobuloid                     = "042edb1dfb614dc385d5ad1b010f2ee3"; //ERROR SHELLS BLACKLIST
    public const string Blobulin                      = "42be66373a3d4d89b91a35c9ff8adfec"; //ERROR SHELLS BLACKLIST
    public const string Poisbulon                     = "e61cab252cfb435db9172adc96ded75f";
    public const string Poisbuloid                    = "fe3fe59d867347839824d5d9ae87f244"; //ERROR SHELLS BLACKLIST
    public const string Poisbulin                     = "b8103805af174924b578c98e95313074"; //ERROR SHELLS BLACKLIST
    public const string Blizzbulon                    = "022d7c822bc146b58fe3b0287568aaa2";
    public const string Leadbulon                     = "ccf6d241dad64d989cbcaca2a8477f01";
    public const string Bloodbulon                    = "062b9b64371e46e195de17b6f10e47c8";
    public const string Poopulon                      = "116d09c26e624bca8cca09fc69c714b3";
    public const string Cubulon                       = "864ea5a6a9324efc95a0dd2407f42810";
    public const string Cubulead                      = "0b547ac6b6fc4d68876a241a88f5ca6a";
    public const string Chancebulon                   = "1bc2a07ef87741be90c37096910843ab";
    //Skulls and Skeletons
    public const string Skusket                       = "af84951206324e349e1f13f9b7b60c1a";
    public const string BlackSkusket                  = "1cec0cdf383e42b19920787798353e46"; //ERROR SHELLS BLACKLIST
    public const string SkusketHead                   = "c2f902b7cbe745efb3db4399927eab34"; //ERROR SHELLS BLACKLIST
    public const string Shelleton                     = "21dd14e5ca2a4a388adab5b11b69a1e1";
    public const string Revolvenant                   = "d5a7b95774cd41f080e517bea07bf495";
    public const string Gunreaper                     = "88f037c3f93b4362a040a87b30770407";
    //public const string Lord_of_the_jammed          = "0d3f7c641557426fbac8596b61c9fb45";
    //Bullats
    public const string Bullat                        = "2feb50a6a40f4f50982e89fd276f6f15";//ERROR SHELLS BLACKLIST
    public const string Shotgat                       = "2d4f8b5404614e7d8b235006acde427a"; //ERROR SHELLS BLACKLIST
    public const string Grenat                        = "b4666cb6ef4f4b038ba8924fd8adf38f";//ERROR SHELLS BLACKLIST
    public const string Spirat                        = "7ec3e8146f634c559a7d58b19191cd43";//ERROR SHELLS BLACKLIST
    public const string KingBullat                    = "1a4872dafdb34fd29fe8ac90bd2cea67";
    public const string Gargoyle                      = "981d358ffc69419bac918ca1bdf0c7f7"; //ERROR SHELLS BLACKLIST
    //Gunjurers
    public const string ApprenticeGunjurer            = "206405acad4d4c33aac6717d184dc8d4";
    public const string Gunjurer                      = "c4fba8def15e47b297865b18e36cbef8";
    public const string HighGunjurer                  = "9b2cf2949a894599917d4d391a0b7394";
    public const string LoreGunjurer                  = "56fb939a434140308b8f257f0f447829";
    //Bookllets
    public const string Bookllet                      = "c0ff3744760c4a2eb0bb52ac162056e6";
    public const string BlueBookllet                  = "6f22935656c54ccfb89fca30ad663a64";
    public const string GreenBookllet                 = "a400523e535f41ac80a43ff6b06dc0bf";
    public const string Necronomicon                  = "216fd3dfb9da439d9bd7ba53e1c76462"; //ERROR SHELLS BLACKLIST
    public const string TabletBookllett               = "78e0951b097b46d89356f004dda27c42"; //ERROR SHELLS BLACKLIST
    //Sliding Cubes
    public const string MountainCube                  = "f155fd2759764f4a9217db29dd21b7eb";
    public const string LeadCube                      = "33b212b856b74ff09252bf4f2e8b8c57";
    public const string FleshCube                     = "3f2026dc3712490289c4658a2ba4a24b";
    //public const string Metal_cube_guy              = "ba928393c8ed47819c2c5f593100a5bc";
    //Mimics
    public const string BrownChestMimic               = "2ebf8ef6728648089babb507dec4edb7";//ERROR SHELLS BLACKLIST
    public const string BlueChestMimic                = "d8d651e3484f471ba8a2daa4bf535ce6";//ERROR SHELLS BLACKLIST
    public const string GreenChestMimic               = "abfb454340294a0992f4173d6e5898a8";//ERROR SHELLS BLACKLIST
    public const string RedChestMimic                 = "d8fd592b184b4ac9a3be217bc70912a2";//ERROR SHELLS BLACKLIST
    public const string BlackChestMimic               = "6450d20137994881aff0ddd13e3d40c8";//ERROR SHELLS BLACKLIST
    public const string RatChestMimic                 = "ac9d345575444c9a8d11b799e8719be0";//ERROR SHELLS BLACKLIST
    public const string PedestalMimic                 = "796a7ed4ad804984859088fc91672c7f";//ERROR SHELLS BLACKLIST
    public const string WallMimic                     = "479556d05c7c44f3b6abb3b2067fc778";//ERROR SHELLS BLACKLIST
    //Gun Nuts
    public const string GunNut                        = "ec8ea75b557d4e7b8ceeaacdf6f8238c";
    public const string ChainGunner                   = "463d16121f884984abe759de38418e48";
    public const string SpectralGunNut                = "383175a55879441d90933b5c4e60cf6f";
    //Det & all weird Det Variants
    public const string Det                           = "ac986dabc5a24adab11d48a4bccf4cb1"; //ERROR SHELLS BLACKLIST
    public const string XDet                          = "48d74b9c65f44b888a94f9e093554977"; //ERROR SHELLS BLACKLIST
    public const string DiagonalXDet                  = "c5a0fd2774b64287bf11127ca59dd8b4"; //ERROR SHELLS BLACKLIST
    public const string VerticalDet                   = "b67ffe82c66742d1985e5888fd8e6a03"; //ERROR SHELLS BLACKLIST
    public const string DiagonalDet                   = "d9632631a18849539333a92332895ebd"; //ERROR SHELLS BLACKLIST
    public const string HorizontalDet                 = "1898f6fe1ee0408e886aaf05c23cc216"; //ERROR SHELLS BLACKLIST
    public const string VerticalXDet                  = "abd816b0bcbf4035b95837ca931169df"; //ERROR SHELLS BLACKLIST
    public const string HorizontalXDet                = "07d06d2b23cc48fe9f95454c839cb361"; //ERROR SHELLS BLACKLIST
    //Buff/Support Enemies
    public const string Gunsinger                     = "cf2b7021eac44e3f95af07db9a7c442c";
    public const string AgedGunsinger                 = "c50a862d19fc4d30baeba54795e8cb93";
    public const string Ammomancer                    = "b1540990a4f1480bbcb3bea70d67f60d";
    public const string Jammomancer                   = "8b4a938cdbc64e64822e841e482ba3d2";
    public const string Jamerlengo                    = "ba657723b2904aa79f9e51bce7d23872";
    //Humans
    public const string GunCultist                    = "57255ed50ee24794b7aac1ac3cfb8a95";
    //public const string Robots_past_human_1         = "1398aaccb26d42f3b998c367b7800b85";
    //public const string Robots_past_human_2         = "9044d8e4431f490196ba697927a4e3d4";
    //public const string Robots_past_human_3         = "40bf8b0d97794a26b8c440425ec8cac1";
    //public const string Robots_past_human_4         = "3590db6c4eac474a93299a908cb77ab2";
    //public const string Dr_wolf                     = "ce2d2a0dced0444fb751b262ec6af08a";
    //Robots
    public const string Gat                           = "9b4fb8a2a60a457f90dcf285d34143ac";
    public const string GreyCylinder                  = "d4f4405e0ff34ab483966fd177f2ece3";//ERROR SHELLS BLACKLIST
    public const string RedCylinder                   = "534f1159e7cf4f6aa00aeea92459065e";//ERROR SHELLS BLACKLIST
    public const string BulletMech                    = "2b6854c0849b4b8fb98eb15519d7db1c";//ERROR SHELLS BLACKLIST
    //Explosive Kin
    public const string GrenadeKin                    = "4d37ce3d666b4ddda8039929225b7ede";
    public const string DynamiteKin                   = "c0260c286c8d4538a697c5bf24976ccf";
    public const string Bombshee                      = "19b420dec96d4e9ea4aebc3398c0ba7a";
    public const string M80Kin                        = "5f15093e6f684f4fb09d3e7e697216b4"; //ERROR SHELLS BLACKLIST
    //Misc Enemies
    public const string RubberKin                     = "6b7ef9e5d05b4f96b04f05ef4a0d1b18";
    public const string Tazie                         = "98fdf153a4dd4d51bf0bafe43f3c77ff";
    public const string SniperShell                   = "31a3ea0c54a745e182e22ea54844a82d";
    public const string Professional                  = "c5b11bfc065d417b9c4d03a5e385fe2c";
    public const string MuzzleWisp                    = "ffdc8680bdaa487f8f31995539f74265";
    public const string MuzzleFlare                   = "d8a445ea4d944cc1b55a40f22821ae69";
    public const string Wizbang                       = "43426a2e39584871b287ac31df04b544";
    public const string Coaler                        = "9d50684ce2c044e880878e86dbada919";
    public const string Fungun                        = "f905765488874846b7ff257ff81d6d0c";
    public const string BulletShark                   = "72d2f44431da43b8a3bae7d8a114a46d";
    public const string ArrowHead                     = "05891b158cd542b1a5f3df30fb67a7ff";//ERROR SHELLS BLACKLIST
    public const string PotFairy                      = "c182a5cb704d460d9d099a47af49c913"; //ERROR SHELLS BLACKLIST
    public const string Musketball                    = "226fd90be3a64958a5b13cb0a4f43e97";//ERROR SHELLS BLACKLIST
    public const string WesternCactus                 = "3b0bd258b4c9432db3339665cc61c356";//ERROR SHELLS BLACKLIST
    public const string CandleKin                     = "37de0df92697431baa47894a075ba7e9";//ERROR SHELLS BLACKLIST
    //Agressive Animals
    public const string Gigi                          = "ed37fa13e0fa4fcf8239643957c51293";
    public const string MisfireBeast                  = "45192ff6d6cb43ed8f1a874ab6bef316";
    public const string PhaserSpider                  = "98ca70157c364750a60f5e0084f9d3e2";
    public const string Gunzookie                     = "6e972cd3b11e4b429b888b488e308551";
    public const string Gunzockie                     = "8a9e9bedac014a829a48735da6daf3da";
    public const string Chameleon                     = "80ab6cd15bfc46668a8844b2975c6c26";//ERROR SHELLS BLACKLIST
    public const string BirdParrot                    = "4b21a913e8c54056bc05cafecf9da880";//ERROR SHELLS BLACKLIST
    public const string WesternSnake                  = "e861e59012954ab2b9b6977da85cb83c";//ERROR SHELLS BLACKLIST
    //Misc Mutants / Weirdos
    public const string Kalibullet                    = "ff4f54ce606e4604bf8d467c1279be3e";//ERROR SHELLS BLACKLIST
    public const string Kbullet                       = "f020570a42164e2699dcf57cac8a495c";//ERROR SHELLS BLACKLIST
    public const string BlueFishBulletKin             = "06f5623a351c4f28bc8c6cda56004b80";//ERROR SHELLS BLACKLIST
    public const string GreenFishBulletKin            = "143be8c9bbb84e3fb3ab98bcd4cf5e5b";//ERROR SHELLS BLACKLIST
    //Misc Strong Enemies
    public const string Tarnisher                     = "475c20c1fd474dfbad54954e7cba29c1";
    public const string Agonizer                      = "3f6d6b0c4a7c4690807435c7b37c35a5";
    public const string LeadMaiden                    = "cd4a4b7f612a4ba9a720b9f97c52f38c";
    public const string GripMaster                    = "22fc2c2c45fb47cf9fb5f7b043a70122";//ERROR SHELLS BLACKLIST
    public const string ShamblingRound                = "98ea2fe181ab4323ab6e9981955a9bca";
    public const string GreatBulletShark              = "b70cbd875fea498aa7fd14b970248920";
    public const string Killithid                     = "3e98ccecf7334ff2800188c417e67c15";
    //public const string Hammer                      = "a38e9dca103c4e4fa4bf478cf9a2f2de";
    public const string Spogre                        = "eed5addcc15148179f300cc0d9ee7f94";
    public const string FridgeMaiden                  = "9215d1a221904c7386b481a171e52859"; //ERROR SHELLS BLACKLIST
    public const string TitanBulletKin                = "c4cf0620f71c4678bb8d77929fd4feff";//ERROR SHELLS BLACKLIST
    public const string TitanBulletKinBoss            = "1f290ea06a4c416cabc52d6b3cf47266";//ERROR SHELLS BLACKLIST
    public const string TitanessBulletKinBoss         = "df4e9fedb8764b5a876517431ca67b86";//ERROR SHELLS BLACKLIST
    //Boss Minions
    public const string Beadie                        = "7b0b1b6d9ce7405b86b75ce648025dd6";
    public const string Tombstoner                    = "cf27dd464a504a428d87a8b2560ad40a";
    public const string AmmocondaBall                 = "f38686671d524feda75261e469f30e0b";//ERROR SHELLS BLACKLIST
    public const string SummonedTreadnaughtsBulletKin = "47bdfec22e8e4568a619130a267eab5b";//ERROR SHELLS BLACKLIST
    public const string MineFlayersBell               = "78a8ee40dff2477e9c2134f6990ef297";//ERROR SHELLS BLACKLIST
    public const string MineFlayersClaymore           = "566ecca5f3b04945ac6ce1f26dedbf4f"; //ERROR SHELLS BLACKLIST
    public const string CandleGuy                     = "eeb33c3a5a8e4eaaaaf39a743e8767bc";
    public const string BulletKingsToadie             = "b5e699a0abb94666bda567ab23bd91c4";
    public const string BulletKingsToadieRevenge      = "d4dd2b2bbda64cc9bcec534b4e920518";
    public const string OldKingsToadie                = "02a14dec58ab45fb8aacde7aacd25b01";
    public const string Fusebot                       = "4538456236f64ea79f483784370bc62f";//ERROR SHELLS BLACKLIST
    public const string Mouser                        = "be0683affb0e41bbb699cb7125fdded6";
    public const string DragunsKnife                  = "78eca975263d4482a4bfa4c07b32e252";
    public const string DragunKnifeAdvanced           = "2e6223e42e574775b56c6349921f42cb";
    public const string MarinesPastImp                = "a9cc6a4e9b3d46ea871e70a03c9f77d4";
    public const string ConvictsPastSoldier           = "556e9f2a10f9411cb9dbfd61e0e0f1e1";
    public const string RobotsPastTerminator          = "12a054b8a6e549dcac58a82b89e319e5";
    //Minibosses
    //public const string Ser_manuel                  = "fc809bd43a4d41738a62d7565456622c";
    public const string Blockner                      = "bb73eeeb9e584fbeaf35877ec176de28";
    public const string BlocknerRematch               = "edc61b105ddd4ce18302b82efdc47178";
    public const string Fuselier                      = "39de9bd6a863451a97906d949c103538";
    public const string ShadowAgunim                  = "db97e486ef02425280129e1e27c33118";
    //Bosses
    //public const string Smiley                      = "ea40fcc863d34b0088f490f4e57f8913";
    //public const string Shades                      = "c00390483f394a849c36143eb878998f";
    public const string GatlingGull                   = "ec6b674e0acd4553b47ee94493d66422"; //Blacklist
    public const string BulletKing                    = "ffca09398635467da3b1f4a54bcfda80"; //ERROR SHELLS BLACKLIST
    public const string Blobulord                     = "1b5810fafbec445d89921a4efb4e42b7"; //ERROR SHELLS BLACKLIST
    public const string Beholster                     = "4b992de5b4274168a8878ef9bf7ea36b"; //Blacklist
    public const string Gorgun                        = "c367f00240a64d5d9f3c26484dc35833"; //Blacklist
    public const string Ammoconda                     = "da797878d215453abba824ff902e21b4"; //Blacklist
    public const string OldKing                       = "5729c8b5ffa7415bb3d01205663a33ef"; //ERROR SHELLS BLACKLIST
    public const string Treadnaught                   = "fa76c8cfdf1c4a88b55173666b4bc7fb"; //Blacklist
    public const string MineFlayer                    = "8b0dd96e2fe74ec7bebc1bc689c0008a"; //Blacklist
    public const string Cannonbalrog                  = "5e0af7f7d9de4755a68d2fd3bbc15df4"; //ERROR SHELLS BLACKLIST
    public const string DoorLord                      = "9189f46c47564ed588b9108965f975c9"; //ERROR SHELLS BLACKLIST
    //public const string Resourceful_rat             = "6868795625bd46f3ae3e4377adce288b";
    //public const string Resourceful_rat_mech        = "4d164ba3f62648809a4a82c90fc22cae";
    //public const string High_priest                 = "6c43fddfd401456c916089fdd1c99b1c";
    //public const string Kill_pillars                = "3f11bbbc439c4086a180eb0fb9990cb4";
    //public const string Wallmonger                  = "f3b04a067a65492f8b279130323b41f0";
    public const string HelicopterAgunim              = "41ee1c8538e8474a82a74c4aff99c712";//Blacklist
    public const string Dragun                        = "465da2bb086a4a88a803f79fe3a27677"; //Blacklist
    public const string DragunAdvanced                = "05b8afe0b6cc4fffa9dc6036fa24c8ec"; //Blacklist
    public const string Lich                          = "cd88c3ce60c442e9aa5b3904d31652bc"; //ERROR SHELLS BLACKLIST
    public const string Megalich                      = "68a238ed6a82467ea85474c595c49c6e"; //ERROR SHELLS BLACKLIST
    public const string Infinilich                    = "7c5d5f09911e49b78ae644d2b50ff3bf"; //ERROR SHELLS BLACKLIST
    //Past Bosses
    //public const string Dr_wolfs_monster            = "8d441ad4e9924d91b6070d5b3438d066";
    //public const string Black_stache                = "8b913eea3d174184be1af362d441910d";
    //public const string Hm_absolution               = "b98b10fca77d469e80fb45f3c5badec5";
    //public const string Interdimensional_horror     = "dc3cd41623d447aeba77c77c99598426";
    //public const string Last_human                  = "880bbe4ce1014740ba6b4e2ea521e49d";
    //public const string Agunim                      = "2ccaa1b7ae10457396a1796decda9cf6";
    //public const string Cannon                      = "39dca963ae2b4688b016089d926308ab";
    //Weird, Unused Bosses and Entities
    //public const string Bunker                      = "8817ab9de885424d9ba83455ead5ffef";
    //public const string Vampire_mantis              = "575a37abca8d414d89c4e251dd606050";
    //public const string Bishop                      = "5d045744405d4438b371eb5ed3e2cdb2";
    //public const string Boss_template               = "7ee0a3fbb3dc417db4c3073ba23e1be8";
    //public const string Shopkeeper_boss             = "70058857b0a641a888ac4389bd10f455";
    //public const string Friendly_bulletKin          = "c1757107b9a44f0c823a707adeb4ae7e";
    //public const string BulletKin_fakery            = "b5503988e3684e8fa78274dd0dda0bf5";
    //public const string Veteran_bulletKin_fakery    = "06a82532447247f9ada1940d079a31a7";
    //public const string Unused_muzzle_flare         = "98e52539e1964749a8bbce0fe6a85d6b";
    //public const string Test_dummy                  = "5fa8c86a65234b538cd022f726af2aea";
    //Passive Critters
    public const string Chicken                       = "76bc43539fc24648bff4568c75c686d1";
    public const string PoopulonsCorn                 = "0ff278534abb4fbaaa65d3f638003648";
    public const string Snake                         = "1386da0f42fb4bcabc5be8feb16a7c38";
    public const string TinyBlobulord                 = "d1c9781fdac54d9e8498ed89210a0238"; //ERROR SHELLS BLACKLIST
    public const string RobotsPastCritter1            = "95ea1a31fc9e4415a5f271b9aedf9b15";
    public const string RobotsPastCritter2            = "42432592685e47c9941e339879379d3a";
    public const string RobotsPastCritter3            = "4254a93fc3c84c0dbe0a8f0dddf48a5a";
    public const string Rat                           = "6ad1cafc268f4214a101dca7af61bc91";
    public const string RatCandle                     = "14ea47ff46b54bb4a98f91ffcffb656d";
    public const string DragunEggSlimeguy             = "8b43a5c59b854eb780f9ab669ec26b7a";
    //Companions
    public const string PortableTurret                = "998807b57e454f00a63d67883fcf90d6";
    //public const string Super_space_turtle          = "3a077fa5872d462196bb9a3cb1af02a3";
    //public const string Dog                         = "c07ef60ae32b404f99e294a6f9acba75";
    //public const string Hunters_past_dog            = "ededff1deaf3430eaf8321d0c6b2bd80";
    //public const string R2g2                        = "1ccdace06ebd42dc984d46cb1f0db6cf";
    public const string FriendlyGatlingGull           = "538669d3b2cd4edca2e3699812bcf2b6";
    public const string Cop                           = "705e9081261446039e1ed9ff16905d04";
    //public const string Caterpillar                 = "d375913a61d1465f8e4ffcf4894e4427";
    public const string Cucco                         = "7bd9c670f35b4b8d84280f52a5cc47f6";
    //public const string Raccoon                     = "e9fa6544000942a79ad05b6e4afb62db";
    //public const string Baby_mimic                  = "e456b66ed3664a4cb590eab3a8ff3814";
    //public const string Pig                         = "fe51c83b41ce4a46b42f54ab5f31e6d0";
    //public const string Blank_companion             = "5695e8ffa77c4d099b4d9bd9536ff35e";
    //public const string Dog_synergy_1               = "ebf2314289ff4a4ead7ea7ef363a0a2e";
    //public const string Dog_synergy_2               = "ab4a779d6e8f429baafa4bf9e5dca3a9";
    //"super_space_turtle_synergy", "9216803e9c894002a4b931d7ea9c6bdf"},
    public const string SuperSpaceTurtleDummy         = "cc9c41aa8c194e17b44ac45f993dd212";
    //public const string Payday_shooter_01           = "45f5291a60724067bd3ccde50f65ac22";
    //public const string Payday_shooter_02           = "41ab10778daf4d3692e2bc4b370ab037";
    //public const string Payday_shooter_03           = "2976522ec560460c889d11bb54fbe758";
    //public const string Turkey                      = "6f9c28403d3248c188c391f5e40774c5";
    //public const string Ser_junkan                  = "c6c8e59d0f5d41969c74e802c9d67d07";
    //public const string Phoenix                     = "11a14dbd807e432985a89f69b5f9b31e";
    //public const string Pig_synergy                 = "86237c6482754cd29819c239403a2de7";
    //public const string Blank_companion_synergy     = "ad35abc5a3bf451581c3530417d89f2c";
    public const string CopAndroid                    = "640238ba85dd4e94b3d6f68888e6ecb8";
    //public const string Baby_good_shelleton         = "3f40178e10dc4094a1565cd4fdc4af56";
    //Turrets (From the Tutorial, and really weird acting. Basically nonfunctional)
    //public const string Tutorial_turret             = "e667fdd01f1e43349c03a18e5b79e579";
    //public const string Faster_tutorial_turret      = "41ba74c517534f02a62f2e2028395c58";
}

// Internal IDs for vanilla items (from the wiki / https://mtgmodders.gitbook.io/etg-modding-guide/various-lists-of-ids-sounds-etc./list-of-item-and-gun-ids)
// TODO: cross reference with actual up to date list from: https://github.com/november-23/ModTheGungeonAPI/blob/main/ModTheGungeonAPI/Content/items.txt
public enum Items {
    MagicLamp                          = 0, //
    Winchester                         = 1, //
    Thompson                           = 2, //
    Screecher                          = 3, //
    StickyCrossbow                     = 4, //
    Awp                                = 5, //
    Zorgun                             = 6, //
    Barrel                             = 7, //
    Bow                                = 8, //
    DuelingPistol                      = 9, //
    MegaDouser                         = 10, //
    Crossbow                           = 12, //
    Thunderclap                        = 13, //
    BeeHive                            = 14, //
    Ak47                               = 15, //
    YariLauncher                       = 16, //
    HeckBlaster                        = 17, //
    Blooper                            = 18, //
    GrenadeLauncher                    = 19, //
    Moonscraper                        = 20, //
    Bsg                                = 21, //
    ShadesRevolver                     = 22, //
    DungeonEagle                       = 23, //
    DartGun                            = 24, //
    M1                                 = 25, //
    NailGun                            = 26, //
    LightGun                           = 27, //
    Mailbox                            = 28, //
    Vertebraek47                       = 29, //
    M1911                              = 30, //
    Klobbe                             = 31, //
    VoidMarshal                        = 32, //
    TearJerker                         = 33, //
    SmileysRevolver                    = 35, //
    Megahand                           = 36, //
    SeriousCannon                      = 37, //
    Magnum                             = 38, //
    Rpg                                = 39, //
    FreezeRay                          = 40, //
    Heroine                            = 41, //
    TrankGun                           = 42, //
    MachinePistol                      = 43, //
    SkullSpitter                       = 45, //
    Jolter                             = 47, //
    SniperRifle                        = 49, //
    Saa                                = 50, //
    RegularShotgun                     = 51, //
    CrescentCrossbow                   = 52, //
    AuGun                              = 53, //
    LaserRifle                         = 54, //
    VoidShotgun                        = 55, //
    _38Special                         = 56, //
    AlienSidearm                       = 57, //
    VoidCoreAssaultRifle               = 58, //
    HegemonyRifle                      = 59, //
    DemonHead                          = 60, //
    BundleOfWands                      = 61, //
    Colt1851                           = 62, //
    Medkit                             = 63, // (HealPlayerItem)
    PotionOfLeadSkin                   = 64, // (ReflectShieldPlayerItem)
    KnifeShield                        = 65, // (KnifeShieldItem)
    ProximityMine                      = 66, // (SpawnObjectPlayerItem)
    Key                                = 67, // (KeyBulletPickup)
    Casing                             = 68, // (CurrencyPickup)
    BulletTime                         = 69, // (TimeSlowPlayerItem)
    Unknown2                           = 70, // (CurrencyPickup)
    Decoy                              = 71, // (SpawnObjectPlayerItem)
    BubbleShield                       = 72, // (ReflectShieldPlayerItem)
    HalfHeart                          = 73, // (HealthPickup)
    _50Casing                          = 74, // (CurrencyPickup)
    EyeJewel                           = 76, // (SimplePuzzleItem)
    SupplyDrop                         = 77, // (SupplyDropItem)
    Ammo                               = 78, // (AmmoPickup)
    Makarov                            = 79, //
    BudgetRevolver                     = 80, //
    Deck4rd                            = 81, //
    ElephantGun                        = 82, //
    UnfinishedGun                      = 83, //
    VulcanCannon                       = 84, //
    Heart                              = 85, // (HealthPickup)
    MarineSidearm                      = 86, //
    GammaRay                           = 87, //
    RobotsRightHand                    = 88, //
    RogueSpecial                       = 89, //
    EyeOfTheBeholster                  = 90, //
    H4mmer                             = 91, //
    Stinger                            = 92, //
    OldGoldie                          = 93, //
    Mac10                              = 94, //
    Akey47                             = 95, //
    M16                                = 96, //
    Polaris                            = 97, //
    Patriot                            = 98, //
    RustySidearm                       = 99, //
    UnicornHorn                        = 100, //
    Scope                              = 102, // (BasicStatPickup)
    Ration                             = 104, // (RationItem)
    FortunesFavor                      = 105, // (FortuneFavorItem)
    Jetpack                            = 106, // (JetpackItem)
    RaidenCoil                         = 107, //
    Bomb                               = 108, // (SpawnObjectPlayerItem)
    IceBomb                            = 109, // (SpawnObjectPlayerItem)
    MagicSweet                         = 110, // (BasicStatPickup)
    HeavyBullets                       = 111, // (BasicStatPickup)
    CartographersRing                  = 112, // (CartographersRingItem)
    RocketPoweredBullets               = 113, // (BasicStatPickup)
    BionicLeg                          = 114, // (BasicStatPickup)
    Ballot                             = 115, // (BasicStatPickup)
    AmmoSynthesizer                    = 116, // (OnKillEnemyItem)
    Eyepatch                           = 118, // (BasicStatPickup)
    Metronome                          = 119, // (MetronomeItem)
    Armor                              = 120, // (HealthPickup)
    Disintegrator                      = 121, //
    Blunderbuss                        = 122, //
    PulseCannon                        = 123, //
    Cactus                             = 124, //
    FlameHand                          = 125, //
    Shotbow                            = 126, //
    Junk                               = 127, // (BasicStatPickup)
    RubeAdyneMk2                       = 128, //
    Com4nd0                            = 129, //
    Glacier                            = 130, //
    UtilityBelt                        = 131, // (BasicStatPickup)
    RingOfMiserlyProtection            = 132, // (MiserlyProtectionItem)
    Backpack                           = 133, // (BasicStatPickup)
    AmmoBelt                           = 134, // (BasicStatPickup)
    CogOfBattle                        = 135, // (CogOfBattleItem)
    C4                                 = 136, // (RemoteMineItem)
    Map                                = 137, // (GungeonMapItem)
    Honeycomb                          = 138, // (SpawnProjectileOnDamagedItem)
    MasterOfUnlocking                  = 140, // (SpawnItemOnRoomClearItem)
    RubeAdynePrototype                 = 142, //
    ShotgunFullOfHate                  = 143, //
    WitchPistol                        = 145, //
    Dragunfire                         = 146, //
    PlaceableKey                       = 147, // (KeyBulletPickup)
    Lies                               = 148, // (BasicStatPickup)
    FaceMelter                         = 149, //
    TShirtCannon                       = 150, //
    TheMembrane                        = 151, //
    TheKiln                            = 152, //
    ShockRifle                         = 153, //
    Trashcannon                        = 154, //
    Singularity                        = 155, // (SpawnObjectPlayerItem)
    LaserLotus                         = 156, //
    BigIron                            = 157, //
    AmuletOfThePitLord                 = 158, // (RingOfPitFriendship)
    GundromedaStrain                   = 159, // (GundromedaStrain)
    GunknightHelmet                    = 160, // (BulletArmorItem)
    GunknightGreaves                   = 161, // (BulletArmorItem)
    GunknightGauntlet                  = 162, // (BulletArmorItem)
    GunknightArmor                     = 163, // (BulletArmorItem)
    HeartSynthesizer                   = 164, // (SpawnItemOnRoomClearItem)
    OiledCylinder                      = 165, // (BasicStatPickup)
    ShelletonKey                       = 166, // (SkeletonKeyItem)
    BloodyEye                          = 167, // (EnemyBulletSpeedItem)
    DoubleVision                       = 168, // (ActiveGunVolleyModificationItem)
    BlackHoleGun                       = 169, //
    IceCube                            = 170, // (ActiveItemCooldownItem)
    GhostBullets                       = 172, // (BasicStatPickup)
    PileOfSouls                        = 173, // (PileOfDarkSoulsPickup)
    PotionOfGunFriendship              = 174, // (ActiveBasicStatItem)
    Tangler                            = 175, //
    GungeonAnt                         = 176, //
    AlienEngine                        = 177, //
    Crestfaller                        = 178, //
    ProtonBackpack                     = 179, //
    Grasschopper                       = 180, //
    WinchesterRifle                    = 181, //
    GreyMauser                         = 182, //
    SerManuelsRevolver                 = 183, //
    TheJudge                           = 184, //
    MachineFist                        = 186, //
    DisarmingPersonality               = 187, // (BasicStatPickup)
    RollingEye                         = 190, // (PassiveReflectItem)
    RingOfFireResistance               = 191, // (DamageTypeModifierItem)
    BugBoots                           = 193, // (PassiveGooperItem)
    FossilizedGun                      = 196, //
    PeaShooter                         = 197, //
    GunslingersAshes                   = 198, //
    LuxinCannon                        = 199, //
    CharmedBow                         = 200, //
    PortableTurret                     = 201, // (SpawnObjectPlayerItem)
    SawedOff                           = 202, //
    Cigarettes                         = 203, // (SpawnObjectPlayerItem)
    IrradiatedLead                     = 204, // (BulletStatusEffectItem)
    PoisonVial                         = 205, // (SpawnObjectPlayerItem)
    CharmHorn                          = 206, // (RadialCharmItem)
    PlaguePistol                       = 207, //
    Plunger                            = 208, //
    SenseOfDirection                   = 209, // (SenseOfDirectionItem)
    Gunbow                             = 210, //
    BallisticBoots                     = 212, // (BasicStatPickup)
    LichyTriggerFinger                 = 213, // (BasicStatPickup)
    CoinCrown                          = 214, // (SpawnItemOnRoomClearItem)
    Box                                = 216, // (CardboardBoxItem)
    OldKnightsShield                   = 219, // (BasicStatPickup)
    TutorialAk47                       = 221, //
    OldKnightsHelm                     = 222, // (BasicStatPickup)
    Cold45                             = 223, //
    Blank                              = 224, // (SilencerItem)
    IceBreaker                         = 225, //
    Wristbow                           = 227, //
    Particulator                       = 228, //
    HegemonyCarbine                    = 229, //
    Helix                              = 230, //
    GildedHydra                        = 231, //
    SpaceFriend                        = 232, // (PlayerOrbitalItem)
    IbombCompanionApp                  = 234, // (BombCompanionAppItem)
    AgedBell                           = 237, // (RadialSlowItem)
    DuctTape                           = 239, // (DuctTapeItem)
    Crutch                             = 240, // (HomingBulletsPassiveItem)
    Scattershot                        = 241, // (GunVolleyModificationItem)
    NapalmStrike                       = 242, // (DirectionalAttackActiveItem)
    InfuriatingNote1                   = 243, // (NotePassiveItem)
    InfuriatingNote2                   = 244, // (NotePassiveItem)
    InfuriatingNote3                   = 245, // (NotePassiveItem)
    InfuriatingNote4                   = 246, // (NotePassiveItem)
    InfuriatingNote5                   = 247, // (NotePassiveItem)
    InfuriatingNote6                   = 248, // (NotePassiveItem)
    Owl                                = 249, // (PlayerOrbitalItem)
    GrapplingHook                      = 250, // (GrapplingHookItem)
    PrizePistol                        = 251, //
    AirStrike                          = 252, // (DirectionalAttackActiveItem)
    GungeonPepper                      = 253, // (AuraItem)
    RingOfChestFriendship              = 254, // (AmazingChestAheadItem)
    AncientHerosBandana                = 255, // (BasicStatPickup)
    HeavyBoots                         = 256, // (HeavyBootsItem)
    Broccoli                           = 258, // (EyeOfTheTigerItem)
    Antibody                           = 259, // (HealingReceivedModificationItem)
    PinkGuonStone                      = 260, // (IounStoneOrbitalItem)
    WhiteGuonStone                     = 262, // (PlayerOrbitalItem)
    OrangeGuonStone                    = 263, // (PlayerOrbitalItem)
    ClearGuonStone                     = 264, // (IounStoneOrbitalItem)
    OldKnightsFlask                    = 267, // (EstusFlaskItem)
    RedGuonStone                       = 269, // (IounStoneOrbitalItem)
    BlueGuonStone                      = 270, // (IounStoneOrbitalItem)
    RiddleOfLead                       = 271, // (EyeOfTheTigerItem)
    IronCoin                           = 272, // (IronCoinItem)
    LaserSight                         = 273, // (LaserSightItem)
    DarkMarker                         = 274, //
    FlareGun                           = 275, //
    Spice                              = 276, // (SpiceItem)
    FatBullets                         = 277, // (BasicStatPickup)
    FrostBullets                       = 278, // (BulletStatusEffectItem)
    SuperHotWatch                      = 279, // (SuperhotItem)
    DrumClip                           = 280, // (BasicStatPickup)
    GungeonBlueprint                   = 281, // (CartographersRingItem)
    HomingBullets                      = 284, // (HomingBulletsPassiveItem)
    BloodBrooch                        = 285, // (RegenerationPassiveItem)
    _1Bullets                          = 286, // (BasicStatPickup)
    BackupGun                          = 287, // (GunVolleyModificationItem)
    BouncyBullets                      = 288, // (BasicStatPickup)
    SevenLeafClover                    = 289, // (SevenLeafCloverItem)
    Sunglasses                         = 290, // (SunglassesItem)
    Meatbun                            = 291, // (HealPlayerItem)
    MolotovLauncher                    = 292, //
    MimicToothNecklace                 = 293, // (MimicToothNecklaceItem)
    RingOfMimicFriendship              = 294, // (MimicRingItem)
    HotLead                            = 295, // (BulletStatusEffectItem)
    MetashopBreachItemOld              = 296, // (ItemBlueprintItem) was YariLauncherDupe1
    HegemonyCredit                     = 297, // (CurrencyPickup)
    ShockRounds                        = 298, // (ComplexProjectileModifier)
    SuperSpaceTurtlesGun               = 299, //
    Dog                                = 300, // (CompanionItem)
    SuperSpaceTurtle                   = 301, // (CompanionItem)
    BulletThatCanKillThePast           = 303, // (BulletThatCanKillThePast)
    ExplosiveRounds                    = 304, // (ComplexProjectileModifier)
    OldCrest                           = 305, // (CathedralCrestItem)
    EscapeRope                         = 306, // (EscapeRopeItem)
    WaxWings                           = 307, // (WingsItem)
    ClusterMine                        = 308, // (SpawnObjectPlayerItem)
    CloranthyRing                      = 309, // (BasicStatPickup)
    FairyWings                         = 310, // (WingsItem)
    Clone                              = 311, // (ExtraLifeItem)
    BlastHelmet                        = 312, // (HelmetItem)
    MonsterBlood                       = 313, // (PassiveGooperItem)
    Nanomachines                       = 314, // (NanomachinesItem)
    Gunboots                           = 315, // (DownwellBootsItem)
    GnawedKey                          = 316, // (SpecialKeyItem)
    R2g2                               = 318, // (CompanionItem)
    Ticket                             = 320, // (ActiveSummonItem)
    GoldAmmolet                        = 321, // (BlankModificationItem)
    LodestoneAmmolet                   = 322, // (BlankModificationItem)
    AngryBullets                       = 323, // (ModifyProjectileOnEnemyImpact)
    ChaosAmmolet                       = 325, // (BlankModificationItem)
    Number2                            = 326, // (CoopPassiveItem)
    Corsair                            = 327, //
    ChargeShot                         = 328, //
    ZillaShotgun                       = 329, //
    TheEmperor                         = 330, //
    ScienceCannon                      = 331, //
    LilBomber                          = 332, //
    Mutation                           = 333, //
    WindUpGun                          = 334, //
    Silencer                           = 335, //
    Pitchfork                          = 336, //
    CompositeGun                       = 337, //
    Gunther                            = 338, //
    Mahoguny                           = 339, //
    LowerCaseR                         = 340, //
    Buzzkill                           = 341, //
    UraniumAmmolet                     = 342, // (BlankModificationItem)
    CopperAmmolet                      = 343, // (BlankModificationItem)
    FrostAmmolet                       = 344, // (BlankModificationItem)
    Fightsabre                         = 345, //
    Huntsman                           = 346, //
    Shotgrub                           = 347, //
    PrimePrimer                        = 348, // (AncientPrimerItem)
    PlanarLead                         = 349, // (AstralSlugItem)
    ObsidianShellCasing                = 350, // (ObsidianShellItem)
    ArcaneGunpowder                    = 351, // (ArcaneGunpowderItem)
    ShadowBullets                      = 352, // (ComplexProjectileModifier)
    EnragingPhoto                      = 353, // (RagePassiveItem)
    MilitaryTraining                   = 354, // (BasicStatPickup)
    ChromesteelAssaultRifle            = 355, //
    TrustyLockpicks                    = 356, // (LockpicksItem)
    CatClaw                            = 357, //
    Railgun                            = 358, //
    CompressedAirTank                  = 359, //
    Snakemaker                         = 360, //
    BulletBore                         = 362, //
    TrickGun                           = 363, //
    HeartOfIce                         = 364, // (SpawnProjectileOnDamagedItem)
    MassShotgun                        = 365, //
    Molotov                            = 366, // (SpawnObjectPlayerItem)
    HuntersJournal                     = 367, // (BasicStatPickup)
    ElTigre                            = 368, //
    BaitLauncher                       = 369, //
    PrototypeRailgun                   = 370, //
    RcRocket                           = 372, //
    AlphaBullets                       = 373, // (ClipBulletModifierItem)
    OmegaBullets                       = 374, // (ClipBulletModifierItem)
    EasyReloadBullets                  = 375, // (MoveAmmoToClipItem)
    BrickBreaker                       = 376, //
    Excaliber                          = 377, //
    Derringer                          = 378, //
    ShotgunFullOfLove                  = 379, //
    BetrayersShield                    = 380, //
    TripleCrossbow                     = 381, //
    Sling                              = 382, //
    FlashRay                           = 383, //
    Phoenix                            = 384, //
    Hexagun                            = 385, //
    FrostGiant                         = 387, //
    CobaltHammer                       = 390, //
    CellKey                            = 392, // (NPCCellKeyItem)
    Anvillain                          = 393, //
    MineCutter                         = 394, //
    StaffOfFirepower                   = 395, //
    TableTechSight                     = 396, // (TableFlipItem)
    TableTechMoney                     = 397, // (TableFlipItem)
    TableTechRocket                    = 398, // (TableFlipItem)
    TableTechRage                      = 399, // (TableFlipItem)
    TableTechBlanks                    = 400, // (TableFlipItem)
    Gungine                            = 401, //
    Snowballer                         = 402, //
    MeltedRock                         = 403, // (CorpseExplodeActiveItem)
    Siren                              = 404, //
    Rattler                            = 406, //
    SixthChamber                       = 407, // (ChamberOfEvilItem)
    BustedTelevision                   = 409, // (RobotUnlockTelevisionItem)
    BatteryBullets                     = 410, // (BulletStatusEffectItem)
    CoolantLeak                        = 411, // (DirectionalAttackActiveItem)
    FriendshipCookie                   = 412, // (HealPlayerItem)
    HerosSword                         = 413, // (HeroSwordItem)
    LiveAmmo                           = 414, // (LiveAmmoItem)
    ReplacementArm                     = 415, // (RobotArmItem)
    Balloon                            = 416, // (RobotArmBalloonsItem)
    Blasphemy                          = 417, //
    TrorcBreachItem                    = 418, // (ItemBlueprintItem) was BugBootsDupe1
    HeartHolster                       = 421, // (BasicStatPickup)
    HeartLunchbox                      = 422, // (BasicStatPickup)
    HeartLocket                        = 423, // (BasicStatPickup)
    HeartBottle                        = 424, // (BasicStatPickup)
    HeartPurse                         = 425, // (BasicStatPickup)
    ShotgaCola                         = 426, // (BasicStatPickup)
    ShotgunCoffee                      = 427, // (BasicStatPickup)
    GooptonBreachItem                  = 429, // (ItemBlueprintItem) was BugBootsDupe2
    LiquidValkyrie                     = 431, // (EnemyBulletSpeedItem)
    JarOfBees                          = 432, // (SpawnObjectPlayerItem)
    StuffedStar                        = 433, // (TemporaryInvulnerabilityPlayerItem)
    BulletIdol                         = 434, // (OnDamagedPassiveItem)
    Mustache                           = 435, // (OnPurchasePassiveItem)
    BloodiedScarf                      = 436, // (BlinkPassiveItem)
    MuscleRelaxant                     = 437, // (GunClassPassiveItem)
    ExplosiveDecoy                     = 438, // (SpawnObjectPlayerItem)
    BracketKey                         = 439, // (DamageEnemiesInRadiusItem)
    RubyBracelet                       = 440, // (ThrownGunPassiveItem)
    EmeraldBracelet                    = 441, // (ThrownGunPassiveItem)
    Badge                              = 442, // (CompanionItem)
    BigBoy                             = 443, // (TargetedAttackPlayerItem)
    Trident                            = 444, //
    TheScrambler                       = 445, //
    ShieldOfTheMaiden                  = 447, // (ActiveShieldItem)
    Boomerang                          = 448, // (SpawnObjectPlayerItem)
    TeleporterPrototype                = 449, // (TeleporterPrototypeItem)
    ArmorSynthesizer                   = 450, // (SpawnItemOnRoomClearItem)
    Pig                                = 451, // (CompanionItem)
    Sponge                             = 452, // (PassiveGooperItem)
    GasMask                            = 453, // (DamageTypeModifierItem)
    HazmatSuit                         = 454, // (DamageTypeModifierItem)
    RingOfTriggers                     = 456, // (OnPlayerItemUsedItem)
    ArmorOfThorns                      = 457, // (SpikedArmorItem)
    RingOfEtherealForm                 = 458, // (GaseousFormPlayerItem)
    ChaffGrenade                       = 460, // (SpawnObjectPlayerItem)
    BlankCompanionsRing                = 461, // (CompanionItem)
    SmokeBomb                          = 462, // (ConsumableStealthItem)
    RingOfTheResourcefulRat            = 463, // (RingOfResourcefulRatItem)
    Shellegun                          = 464, //
    TableTechStun                      = 465, // (TableFlipItem)
    GreenGuonStone                     = 466, // (IounStoneOrbitalItem)
    MasterRound5                       = 467, // (BasicStatPickup)
    MasterRound3                       = 468, // (BasicStatPickup)
    MasterRound1                       = 469, // (BasicStatPickup)
    MasterRound4                       = 470, // (BasicStatPickup)
    MasterRound2                       = 471, // (BasicStatPickup)
    GummyGun                           = 472, //
    HiddenCompartment                  = 473, // (BasicStatPickup)
    AbyssalTentacle                    = 474, //
    QuadLaser                          = 475, //
    MicrotransactionGun                = 476, //
    Origuni                            = 477, //
    Banana                             = 478, //
    SuperMeatGun                       = 479, //
    MakeshiftCannon                    = 480, //
    Camera                             = 481, //
    Gunzheng                           = 482, //
    Tetrominator                       = 483, //
    Devolver                           = 484, //
    Orange                             = 485, // (HealPlayerItem)
    TreadnaughtCannon                  = 486, //
    BookOfChestAnatomy                 = 487, // (ChestBrokenImprovementItem)
    RingOfChestVampirism               = 488, // (ChestBrokenItem)
    GunSoul                            = 489, // (ExtraLifeItem)
    BrickOfCash                        = 490, // (SnitchBrickItem)
    Wingman                            = 491, // (PlayerOrbitalItem)
    Wolf                               = 492, // (CompanionItem)
    BriefcaseOfCash                    = 493, // (BriefcaseFullOfCashItem)
    GalacticMedalOfValor               = 494, // (BasicStatPickup)
    Unity                              = 495, // (OurPowersCombinedItem)
    MetashopBreachItemGun              = 497, // (ItemBlueprintItem) was YariLauncherDupe2
    ElderBlank                         = 499, // (ReusableBlankitem)
    HipHolster                         = 500, // (FireOnReloadItem)
    MetashopBreachItemItem             = 501, // (ItemBlueprintItem) was YariLauncherDupe3
    HmAbsolutionRockets                = 502, // (DoNothingActiveItem)
    Bullet                             = 503, //
    HyperLightBlaster                  = 504, //
    MagnumWickedSister                 = 505, // was HuntsmanDupe1
    ReallySpecialLute                  = 506, //
    Starpew                            = 507, //
    DuelingLaser                       = 508, //
    Jk47                               = 510, //
    _3rdPartyController                = 511, //
    Shell                              = 512, //
    Poxcannon                          = 513, //
    DirectionalPad                     = 514, //
    MourningStar                       = 515, //
    TripleGun                          = 516, //
    TripleGunForm2                     = 517, // was TheJudgeDupe1
    TripleGunForm3                     = 518, // was TheJudgeDupe2
    CombinedRifle                      = 519, //
    BalloonGun                         = 520, //
    ChanceBullets                      = 521, // (ProjectileRandomizerItem)
    StoutBullets                       = 523, // (StoutBulletsItem)
    Bloody9mm                          = 524, // (RandomProjectileReplacementItem)
    LamentConfigurum                   = 525, // (PuzzleBoxItem)
    SpringheelBoots                    = 526, // (PegasusBootsItem)
    CharmingRounds                     = 527, // (BulletStatusEffectItem)
    ZombieBullets                      = 528, // (ReturnAmmoOnMissedShotItem)
    BattleStandard                     = 529, // (BattleStandardItem)
    RemoteBullets                      = 530, // (GuidedBulletsPassiveItem)
    FlakBullets                        = 531, // (ComplexProjectileModifier)
    GildedBullets                      = 532, // (ScalingStatBoostItem)
    MagicBullets                       = 533, // (BulletStatusEffectItem)
    RealCoolBow                        = 535, // was BowDupe1 (unfinished item???)
    Relodestone                        = 536, // (RelodestoneItem)
    VorpalGun                          = 537, //
    SilverBullets                      = 538, // (SilverBulletsPassiveItem)
    BoxingGlove                        = 539, //
    GlassCannon                        = 540, //
    Casey                              = 541, //
    StrafeGun                          = 542, //
    ThePredator                        = 543, //
    Ac15Unarmored                      = 544, // was PatriotDupe1
    Ac15                               = 545, //
    Windgunner                         = 546, //
    KnightsGun                         = 550, //
    CrownOfGuns                        = 551, //
    Bottle                             = 558, // (EmptyBottleItem)
    TheFatLine                         = 562, //
    TheExotic                          = 563, //
    FullMetalJacket                    = 564, // (AutoblankVestItem)
    GlassGuonStone                     = 565, // (IounStoneOrbitalItem)
    RadGun                             = 566, //
    RollBomb                           = 567, // (FireVolleyOnRollItem)
    HelixBullets                       = 568, // (GunVolleyModificationItem)
    ChaosBullets                       = 569, // (ChaosBulletsItem)
    YellowChamber                      = 570, // (YellowChamberItem)
    CursedBullets                      = 571, // (ScalingStatBoostItem)
    ChickenFlute                       = 572, // (CompanionItem)
    ChestTeleporter                    = 573, // (ChestTeleporterItem)
    WoodenBlasphemy                    = 574, //
    DougBreachItem                     = 575, // (ItemBlueprintItem) was BugBootsDupe3
    RobotsLeftHand                     = 576, //
    TurboGun                           = 577, //
    Sprun                              = 578, // (SprenOrbitalItem)
    BlankBullets                       = 579, // (ComplexProjectileModifier)
    Junkan                             = 580, // (CompanionItem)
    VoidCoreCannon                     = 593, //
    MoonlightTiara                     = 594, //
    LifeOrb                            = 595, //
    Teapot                             = 596, //
    MrAccretionJr                      = 597, //
    StoneDome                          = 598, //
    BubbleBlaster                      = 599, //
    PartialAmmo                        = 600, // (AmmoPickup)
    BigShotgun                         = 601, //
    Gunner                             = 602, //
    LameyGun                           = 603, //
    Slinger                            = 604, //
    LootBag                            = 605, // (BankBagItem)
    ClownMask                          = 607, // (BankMaskItem)
    MutationNeoTechYo                  = 608, //
    RubeAdyneRubensteinsMonster        = 609, //
    WoodBeam                           = 610, //
    Ak47IslandForme                    = 611, //
    HeroineWaveBeam                    = 612, //
    HeroineIceBeam                     = 613, //
    HeroinePlasmaBeam                  = 614, //
    HeroineHyberBeam                   = 615, //
    CaseyCarefulIteration              = 616, //
    MegahandQuickBoomerang             = 617, //
    MegahandTimeStopper                = 618, //
    MegahandMetalBlade                 = 619, //
    MegahandLeafShield                 = 620, //
    MegahandAtomicFire                 = 621, //
    MegahandBubbleLead                 = 622, //
    MegahandAirShooter                 = 623, //
    MegahandCrashBomber                = 624, //
    Drill                              = 625, // (PaydayDrillItem)
    Elimentaler                        = 626, //
    PlatinumBullets                    = 627, // (PlatinumBulletsItem)
    Bumbullets                         = 630, // (GunVolleyModificationItem)
    HoleyGrail                         = 631, // (BlankPersonalityItem)
    Turkey                             = 632, // (CompanionItem)
    TableTechShotgun                   = 633, // (TableFlipItem)
    CrisisStone                        = 634, // (CrisisStoneItem)
    Snowballets                        = 636, // (SnowballBulletsItem)
    WeirdEgg                           = 637, // (GungeonEggItem)
    DevolverRounds                     = 638, // (ComplexProjectileModifier)
    VorpalBullets                      = 640, // (ComplexProjectileModifier)
    GoldJunk                           = 641, // (BasicStatPickup)
    Daruma                             = 643, // (KiPulseItem)
    PortableTableDevice                = 644, // (FoldingTableItem)
    TurtleProblem                      = 645, // (MulticompanionItem)
    ChamberGun                         = 647, //
    TanglerFullCircle                  = 648, // was LowerCaseRDupe1
    UppercaseR                         = 649, //
    PaydayWinchester                   = 650, //
    RogueSpecialAlt                    = 651, // was RogueSpecialDupe1
    BudgetRevolverAlt                  = 652, // was BudgetRevolverDupe1
    GunPiece                           = 654, // (FragileGunItemPiece)
    HungryBullets                      = 655, // (ComplexProjectileModifier)
    KrullerGlaive                      = 656, //
    ChamberGunOubliette                = 657, // was FlashRayDupe1
    ChamberGunForge                    = 658, // was ProtonBackpackDupe1
    ChamberGunHollow                   = 659, // was TheExoticDupe1
    ChamberGunProper                   = 660, // was RegularShotgunDupe1
    OrbitalBullets                     = 661, // (GunVolleyModificationItem)
    PartiallyEatenCheese               = 662, // (CheeseWheelItem)
    ResourcefulSack                    = 663, // (RatPackItem)
    BabyGoodMimic                      = 664, // (CompanionItem)
    MachoBrace                         = 665, // (MachoBraceItem)
    TableTechHeat                      = 666, // (TableFlipItem)
    RatBoots                           = 667, // (RatBootsItem)
    EnemyElimentaler                   = 668, //
    HighDragunfire                     = 670, //
    GammaRayBetaRay                    = 671, //
    ElephantGunTheElephantInTheRoom    = 672, //
    MachinePistolPistolMachine         = 673, //
    PeaShooterPeaCannon                = 674, //
    DuelingPistolDualingPistol         = 675, //
    LaserRifleLaserLightShow           = 676, //
    DragunfireKalibreath               = 677, //
    BlunderbussBlunderbrace            = 678, //
    SnowballerSnowballShotgun          = 679, //
    ExcaliberArmoredCorps              = 680, //
    _38SpecialDetectiveMode            = 681, // was _38SpecialUnknown
    PlaguePistolPandemicPistol         = 682, //
    ThunderclapAlistairsLadder         = 683, //
    M1M1MultiTool                      = 684, //
    ThompsonFutureGangster             = 685, //
    CorsairBlackFlag                   = 686, //
    CrestfallerFiveOclockSomewhere     = 687, //
    BananaFruitsAndVegetables          = 688, //
    AbyssalTentacleKalibersGrip        = 689, //
    KlobbeKlobberingTime               = 690, //
    MolotovLauncherSpecialReserve      = 691, //
    NailGunNailedIt                    = 692, //
    GunbowShowAcrossTheBow             = 693, //
    BigIronIronSlug                    = 694, //
    HyperLightBlasterHardLight         = 695, //
    AlienSidearmChiefMaster            = 696, //
    ShockRifleBatteryPowered           = 697, //
    FlameHandMaximizeSpell             = 698, //
    HegemonyRifleHegemonySpecialForces = 699, //
    CactusCactusFlower                 = 700, //
    LuxinCannonNoxinCannon             = 701, //
    FaceMelterAlternativeRock          = 702, //
    BeeHiveApiary                      = 703, //
    TrashcannonRecyclingBin            = 704, //
    FlashRaySaviorOfTheUniverse        = 705, //
    FlareGunFiringWithFlair            = 706, //
    VulcanCannonNotQuiteAsMini         = 707, //
    HelixDoubleDoubleHelix             = 708, //
    BarrelLikeShootingFish             = 709, //
    FreezeRayIceCap                    = 710, //
    LightGunPeripheralVision           = 711, //
    RaidenCoilRaiden                   = 712, //
    MoonscraperDoubleMoon7             = 713, //
    LaserLotusLotusBloom               = 714, //
    H4mmerHammerAndNail                = 715, //
    AwpArcticWarfare                   = 716, //
    BulletBoreCerebralBros             = 717, //
    PolarisSquareBrace                 = 718, //
    LilBomberKingBomber                = 719, //
    ProtonBackpackElectronPack         = 720, //
    JolterHeavyJolt                    = 721, //
    PitchforkPitchPerfect              = 722, //
    Com4nd0CommammoBelt                = 723, //
    HegemonyCarbineRubyCarbine         = 724, //
    TearJerkerUnknown                  = 725, //
    Akey47AkeyBreaky                   = 726, //
    RatKey                             = 727, // (KeyBulletPickup)
    GunderfuryLv50                     = 728, // was Unknown7
    GunderfuryLv60                     = 729, // was Unknown8
    GunderfuryLv40                     = 730, // was Unknown9
    GunderfuryLv30                     = 731, // was Unknown10
    GunderfuryLv10                     = 732, //
    GunderfuryLv20                     = 733, // was Unknown11
    MimicGun                           = 734, //
    Serpent                            = 735, // (PlayerOrbitalItem)
    PhoenixPhoenixUp                   = 736, //
    BetrayersShieldBetrayersLies       = 737, //
    LowerCaseRUnknown                  = 738, //
    GungeonAntGreatQueenAnt            = 739, //
    BuzzkillNotSoSawedOff              = 740, //
    TearJerkerWrathOfTheBlam           = 741, //
    AlienEngineContrail                = 742, //
    RadGunKungFuHippieRappinSurfer     = 743, //
    OriguniParchmental                 = 744, //
    IceBreakerGunderlord               = 745, //
    TurtineGun                         = 747, // was HighDragunfireUnknown
    SunlightJavelin                    = 748, //
    ShotbowSecondAccident              = 749, //
    DungeonEagleDontHootTheMessenger   = 750, //
    BigGun                             = 751, // was MagnumUnknownSynergy
    WestBroNomesRevolver               = 752, // was SmileysRevolverUnknownSynergy1
    WestBroTucosRevolver               = 753, // was SmileysRevolverUnknownSynergy2
    WestBroAngelsRevolver              = 754, // was SmileysRevolverUnknownSynergy3
    Evolver                            = 755, //
    EvolverSponge                      = 756, // was ShellUnknownSynergy1
    EvolverFlatworm                    = 757, // was ShellUnknownSynergy2
    EvolverSnail                       = 758, // was ShellUnknownSynergy3
    EvolverFrog                        = 759, // was ShellUnknownSynergy4
    EvolverDragon                      = 760, // was ShellUnknownSynergy5
    HighKaliber                        = 761, //
    FinishedGun                        = 762, //
    ChamberGunHell                     = 763, // was RegularShotgunUnknownSynergy1
    ChamberGunAbbey                    = 806, // was UnfinishedGunUnknownSynergy2
    ChamberGunMines                    = 807, // was UnfinishedGunUnknownSynergy3
    ChamberGunRatLair                  = 808, // was TheExoticUnknownSynergy1
    MarineSidearmAlt                   = 809, //
    RustySidearmAlt                    = 810, //
    DartGunAlt                         = 811, //
    RobotsRightHandAlt                 = 812, //
    BlasphemyAlt                       = 813, //
    MagazineRack                       = 814, // (MagazineRackItem)
    LichsEyeBullets                    = 815, // (SynergyCompletionItem)
    TrankGunINeedScissors              = 816, // was TrankGunDupe1
    CatBulletKingThrone                = 817, // (WingsItem)
    BabyGoodShelleton                  = 818, // (CompanionItem)
    GlassCannonSteelSkin               = 819, //
    ShadowClone                        = 820, // (SpawnObjectPlayerItem)
    Scouter                            = 821, // (RatchetScouterItem)
    KatanaBullets                      = 822, // (ComplexProjectileModifier)
    ChamberGunRNG                      = 823, // was WoodBeamDupe1
}

public static class ItemHelper {
    public static PickupObject Get(Items i)
    {
        return PickupObjectDatabase.GetById((int)i);
    }
}

public class ExtendedColours // stolen from NN
{
    //New Colours
    public static Color carrionRed = new Color(176 / 255f, 4f / 255f, 4f / 255f);
    public static Color pink = new Color(242f / 255f, 116f / 255f, 225f / 255f);
    public static Color paleYellow = new Color(242f / 255f, 238f / 255f, 148f / 255f);
    public static Color lime = new Color(111f / 255f, 252f / 255f, 3f / 255f);
    public static Color brown = new Color(122f / 255f, 71f / 255f, 16f / 255f);
    public static Color orange = new Color(240f / 255f, 160f / 255f, 22f / 255f);
    public static Color vibrantOrange = new Color(255f / 255f, 144f / 255f, 41f / 255f);
    public static Color purple = new Color(171f / 255f, 22f / 255f, 240f / 255f);
    public static Color skyblue = new Color(130f / 255f, 230f / 255f, 2255f / 255f);
    public static Color honeyYellow = new Color(255f / 255f, 180f / 255f, 18f / 255f);
    public static Color maroon = new Color(105f / 255f, 7f / 255f, 9f / 255f);
    public static Color veryDarkRed = new Color(71f / 255f, 4f / 255f, 3f / 255f);
    public static Color plaguePurple = new Color(242f / 255f, 161f / 255f, 255f / 255f);
    public static Color darkBrown = new Color(74f / 255f, 22f / 255f, 5f / 255f);

    // //Colours  taken from Status effects
    // public static Color freezeBlue = StaticStatusEffects.chaosBulletsFreeze.TintColor;
    // public static Color poisonGreen = StaticStatusEffects.irradiatedLeadEffect.TintColor;
    // public static Color charmPink = StaticStatusEffects.charmingRoundsEffect.TintColor;

    // //Colours taken from items
    // public static Color cursedBulletsPurple = Gungeon.Game.Items["cursed_bullets"].GetComponent<ScalingStatBoostItem>().TintColor;
    // public static Color gildedBulletsGold = Gungeon.Game.Items["gilded_bullets"].GetComponent<ScalingStatBoostItem>().TintColor;
    // public static Color silvedBulletsSilver = Gungeon.Game.Items["silver_bullets"].GetComponent<SilverBulletsPassiveItem>().TintColor;
    // public static Color frostBulletsTint = Gungeon.Game.Items["frost_bullets"].GetComponent<BulletStatusEffectItem>().TintColor;
    // public static Color shadowBulletsBlue = new Color(0.35f, 0.25f, 0.65f, 1f);

}

// public static class EasyPlaceableObjects // stolen from NN
// {
//     public static GameObject CoffinVert = LoadHelper.LoadAssetFromAnywhere<GameObject>("Coffin_Vertical");
//     public static GameObject CoffinHoriz = LoadHelper.LoadAssetFromAnywhere<GameObject>("Coffin_Horizontal");
//     public static GameObject Brazier = LoadHelper.LoadAssetFromAnywhere<DungeonPlaceable>("brazier").variantTiers[0].GetOrLoadPlaceableObject;
//     public static GameObject CursedPot = LoadHelper.LoadAssetFromAnywhere<DungeonPlaceable>("Curse Pot").variantTiers[0].GetOrLoadPlaceableObject;
//     public static GameObject GenericBarrel = LoadHelper.LoadAssetFromAnywhere<DungeonPlaceable>("Barrel_collection").variantTiers[0].nonDatabasePlaceable;
//     public static DungeonPlaceable GenericBarrelDungeonPlaceable = LoadHelper.LoadAssetFromAnywhere<DungeonPlaceable>("Barrel_collection");
//     public static GameObject PoisonBarrel = LoadHelper.LoadAssetFromAnywhere<GameObject>("Yellow Drum");
//     public static GameObject MetalExplosiveBarrel = LoadHelper.LoadAssetFromAnywhere<GameObject>("Red Drum");
//     public static GameObject ExplosiveBarrel = LoadHelper.LoadAssetFromAnywhere<GameObject>("Red Barrel");
//     public static GameObject WaterBarrel = LoadHelper.LoadAssetFromAnywhere<GameObject>("Blue Drum");
//     public static GameObject OilBarrel = LoadHelper.LoadAssetFromAnywhere<GameObject>("Purple Drum");
//     public static GameObject IceBomb = LoadHelper.LoadAssetFromAnywhere<GameObject>("Ice Cube Bomb");
//     public static GameObject TableHorizontal = LoadHelper.LoadAssetFromAnywhere<GameObject>("Table_Horizontal");
//     public static GameObject TableVertical = LoadHelper.LoadAssetFromAnywhere<GameObject>("Table_Vertical");
//     public static GameObject TableHorizontalStone = LoadHelper.LoadAssetFromAnywhere<GameObject>("Table_Horizontal_Stone");
//     public static GameObject TableVerticalStone = LoadHelper.LoadAssetFromAnywhere<GameObject>("Table_Vertical_Stone");
//     public static GameObject SpikeTrap = LoadHelper.LoadAssetFromAnywhere<GameObject>("trap_spike_gungeon_2x2");
//     public static GameObject FlameTrap = LoadHelper.LoadAssetFromAnywhere<GameObject>("trap_flame_poofy_gungeon_1x1");
//     public static GameObject HangingPot = LoadHelper.LoadAssetFromAnywhere<GameObject>("Hanging_Pot");
//     public static GameObject DeadBlow = LoadHelper.LoadAssetFromAnywhere<GameObject>("Forge_Hammer");
//     public static GameObject ChestTruth = LoadHelper.LoadAssetFromAnywhere<GameObject>("TruthChest");
//     public static GameObject ChestRat = LoadHelper.LoadAssetFromAnywhere<GameObject>("Chest_Rat");
//     public static GameObject Mirror = LoadHelper.LoadAssetFromAnywhere<GameObject>("Shrine_Mirror");
//     public static GameObject FoldingTable = ItemHelper.Get(Items.PortableTableDevice).GetComponent<FoldingTableItem>().TableToSpawn.gameObject;
//     public static GameObject BabyDragunNPC = LoadHelper.LoadAssetFromAnywhere<GameObject>("BabyDragunJail");
// }

public static class Explosions
{
    public static ExplosionData DefaultSmall    =
        GameManager.Instance.Dungeon.sharedSettingsPrefab.DefaultSmallExplosionData;
    public static ExplosionData DefaultLarge    =
        GameManager.Instance.Dungeon.sharedSettingsPrefab.DefaultExplosionData;
    public static ExplosionData AirStrike       =
        ItemHelper.Get(Items.AirStrike).GetComponent<DirectionalAttackActiveItem>().barrageExplosionData;
    public static ExplosionData ExplosiveRounds =
        ItemHelper.Get(Items.ExplosiveRounds).GetComponent<ComplexProjectileModifier>().ExplosionData;
    public static ExplosionData FlareGun =
        ItemHelper.Get(Items.FlareGun).GetComponent<BarrageSynergyProcessor>().Barrage.barrageExplosionData;
    public static ExplosionData MeltedRock =
        ItemHelper.Get(Items.MeltedRock).GetComponent<CorpseExplodeActiveItem>().CorpseExplosionData;
    public static ExplosionData EmergencyCrate =
        ResourceManager.LoadAssetBundle("brave_resources_001").LoadAsset<GameObject>("EmergencyCrate")
          .GetComponent<EmergencyCrateController>().ExplosionData;

    // public static ExplosionData Decoy =
    //     ItemHelper.Get(Items.Decoy).GetComponent<SpawnObjectPlayerItem>().objectToSpawn.GetComponent<Decoy>().DeathExplosion;
}

public static class EasyGoopDefinitions  // mostly stolen from NN
{
    //Basegame Goops
    public static GoopDefinition FireDef;
    public static GoopDefinition OilDef;
    public static GoopDefinition PoisonDef;
    public static GoopDefinition BlobulonGoopDef;
    public static GoopDefinition WebGoop;
    public static GoopDefinition WaterGoop;
    public static GoopDefinition CharmGoopDef;
    public static GoopDefinition GreenFireDef;
    public static GoopDefinition CheeseDef;

    //Cwaff Goops
    public static GoopDefinition SeltzerGoop;
    public static GoopDefinition SuperSeltzerGoop;
    public static GoopDefinition CoffeeGoop;
    public static GoopDefinition SuperCoffeeGoop;
    public static GoopDefinition HolyGoop;
    public static GoopDefinition GreenOilGoop;
    public static GoopDefinition ToothpasteGoop;

    public static List<GoopDefinition> ColorGoops = new List<GoopDefinition>();
    public static List<Color> ColorGoopColors     = new List<Color>
    {
        ExtendedColours.pink,
        Color.red,
        ExtendedColours.orange,
        Color.yellow,
        Color.green,
        Color.blue,
        ExtendedColours.purple,
        Color.cyan,
    };
    private static string[] baseGoopAssets = new string[]
    {
        "assets/data/goops/napalmgoopthatworks.asset",
        "assets/data/goops/oil goop.asset",
        "assets/data/goops/poison goop.asset",
        "assets/data/goops/blobulongoop.asset",
        "assets/data/goops/phasewebgoop.asset",
        "assets/data/goops/water goop.asset",
    };

    public static void DefineDefaultGoops()
    {
        //Sets up the goops that have to be extracted from asset bundles
        AssetBundle assetBundle = ResourceManager.LoadAssetBundle("shared_auto_001");
        List<GoopDefinition> baseGoops = new List<GoopDefinition>();
        foreach (string text in EasyGoopDefinitions.baseGoopAssets)
        {
            GoopDefinition goopDefinition;
            try
            {
                GameObject gameObject = assetBundle.LoadAsset(text) as GameObject;
                goopDefinition = gameObject.GetComponent<GoopDefinition>();
            }
            catch
            {
                goopDefinition = (assetBundle.LoadAsset(text) as GoopDefinition);
            }
            goopDefinition.name = text.Replace("assets/data/goops/", "").Replace(".asset", "");
            baseGoops.Add(goopDefinition);
        }
        assetBundle = null;

        //Define the asset bundle goops
        FireDef         = baseGoops[0];
        OilDef          = baseGoops[1];
        PoisonDef       = baseGoops[2];
        BlobulonGoopDef = baseGoops[3];
        WebGoop         = baseGoops[4];
        WaterGoop       = baseGoops[5];

        //Define item-based goops
        CharmGoopDef = ItemHelper.Get(Items.FairyWings).GetComponent<WingsItem>().RollGoop;
        GreenFireDef = Items.FlameHandMaximizeSpell.AsGun().DefaultModule.projectiles[0].GetComponent<GoopModifier>().goopDefinition;
        CheeseDef    = Items.ChamberGunRatLair.AsGun().DefaultModule.projectiles[0].GetComponent<GoopModifier>().goopDefinition;

        //Define colored water goop for paintball gun
        for (int i = 0; i < ColorGoopColors.Count; i++)
        {
            GoopDefinition g   = UnityEngine.Object.Instantiate<GoopDefinition>(WaterGoop);
            g.CanBeElectrified = false;
            g.baseColor32      = ColorGoopColors[i];
            ColorGoops.Add(g);
        }

        //Set up Seltzer Pelter goop
        SeltzerGoop = UnityEngine.Object.Instantiate<GoopDefinition>(WaterGoop);
            SeltzerGoop.CanBeElectrified = true;
            SeltzerGoop.usesAmbientGoopFX = true;
            SeltzerGoop.ambientGoopFXChance = 0.003f;
            SeltzerGoop.ambientGoopFX = VFX.CreatePool("seltzer_sparkles", fps: 10, loops: false);

        //Set up mastered Seltzer Pelter goop
        SuperSeltzerGoop = UnityEngine.Object.Instantiate<GoopDefinition>(SeltzerGoop);
            SuperSeltzerGoop.CanBeElectrified = false; //TODO; temp
            SuperSeltzerGoop.AppliesSpeedModifierContinuously = true;
            SuperSeltzerGoop.SpeedModifierEffect = new GameActorHiccupEffect(){
                AffectsPlayers               = false,
                AffectsEnemies               = true,
                effectIdentifier             = "hiccup goop",
                stackMode                    = GameActorEffect.EffectStackingMode.Refresh,
                duration                     = GameActorHiccupEffect._HICCUP_PERSIST_TIME,
                maxStackedDuration           = GameActorHiccupEffect._HICCUP_PERSIST_TIME,
                SpeedMultiplier              = 1.0f,
                CooldownMultiplier           = 1f,
            };

        //Set up Macchi Auto goop
        CoffeeGoop = UnityEngine.Object.Instantiate<GoopDefinition>(WaterGoop);
            CoffeeGoop.baseColor32                      = MacchiAuto._OverdoseTint;
            CoffeeGoop.CanBeElectrified                 = false;
            CoffeeGoop.usesAmbientGoopFX                = true;
            CoffeeGoop.ambientGoopFXChance              = 0.0015f;
            CoffeeGoop.ambientGoopFX                    = VFX.CreatePool("coffee_bubbles", fps: 20, loops: false, scale: 0.5f, anchor: Anchor.MiddleCenter);
            CoffeeGoop.AppliesSpeedModifierContinuously = true;
            CoffeeGoop.SpeedModifierEffect = new GameActorCaffeineGoopEffect(){
                AffectsPlayers               = true,
                AffectsEnemies               = false,
                effectIdentifier             = "coffee goop",
                stackMode                    = GameActorEffect.EffectStackingMode.Refresh,
                duration                     = 0.05f,
                maxStackedDuration           = 0.05f,
                SpeedMultiplier              = 2.0f,
                CooldownMultiplier           = 1f,
                OnlyAffectPlayerWhenGrounded = true,
            };

        //Set up mastered Macchi Auto goop
        SuperCoffeeGoop = UnityEngine.Object.Instantiate<GoopDefinition>(CoffeeGoop);
            SuperCoffeeGoop.SpeedModifierEffect = new GameActorCaffeineGoopEffect(){
                AffectsPlayers               = true,
                AffectsEnemies               = false,
                effectIdentifier             = "super coffee goop",
                stackMode                    = GameActorEffect.EffectStackingMode.Refresh,
                duration                     = 0.05f,
                maxStackedDuration           = 0.05f,
                SpeedMultiplier              = 4.0f,
                CooldownMultiplier           = 1f,
                OnlyAffectPlayerWhenGrounded = true,
            };

        //Set up Holy Water Gun mastery goop
        HolyGoop = UnityEngine.Object.Instantiate<GoopDefinition>(CharmGoopDef);
            HolyGoop.CanBeElectrified = true;
            HolyGoop.usesAmbientGoopFX = true;
            HolyGoop.ambientGoopFXChance = 0.004f;
            HolyGoop.ambientGoopFX = SeltzerGoop.ambientGoopFX;
            HolyGoop.AppliesSpeedModifierContinuously = true;
            HolyGoop.eternal = true;
            HolyGoop.AppliesCharm = false;
            HolyGoop.lifespan = 20f;
            HolyGoop.SpeedModifierEffect = new GameActorHolyGoopEffect(){
                AffectsPlayers               = true,
                AffectsEnemies               = false,
                effectIdentifier             = "coffee goop",
                stackMode                    = GameActorEffect.EffectStackingMode.Refresh,
                duration                     = 0.25f,
                maxStackedDuration           = 0.25f,
                SpeedMultiplier              = 1f, //NOTE: use a 1.0 speed multiplier since this isn't a true speed effect
                CooldownMultiplier           = 1f,
                OnlyAffectPlayerWhenGrounded = false,
            };

        //Set up Green Oil Goop
        GreenOilGoop = UnityEngine.Object.Instantiate<GoopDefinition>(OilDef);
            GreenOilGoop.UsesGreenFire = true;

        //Set up Toothpaste Goop
        ToothpasteGoop = UnityEngine.Object.Instantiate<GoopDefinition>(SeltzerGoop);
            ToothpasteGoop.lifespan = 10f; // lower than water == 15, but refreshed by toothbrush
            ToothpasteGoop.CanBeElectrified = false; // we use the electric semaphore for our own tracking, so disallow electrifying toothpaste goop
            ToothpasteGoop.ambientGoopFXChance = 0.01f;
            ToothpasteGoop.ambientGoopFX = VFX.CreatePool("toothpaste_bubbles", fps: 24, loops: false);
    }
}
