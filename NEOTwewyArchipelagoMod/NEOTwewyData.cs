using Il2Cpp;
using MelonLoader;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.Playables;

namespace NEOTwewyArchipelagoMod
{


    public static class NEOTwewyDataManager
    {
        public static List<long> LIMITED_MATERIAL = new List<long>([
            5107,    //Axion
            5108,    //Dilaton
            5109,    //Dibaryon
            5110,    //Sfermion
            ]);

        public static long DIVE_FP_ID = 30000; //FP_ITEM_ID

        //List of all items we can get from Archipelago that belong to our game
         public static Dictionary<String, NEOTwewyItemData> item_data = new() {
           {"Shockwave", new NEOTwewyItemData(1000,1000)},
           {"Azamaru", new NEOTwewyItemData(1001,1001)},
           {"Shishio", new NEOTwewyItemData(1002,1002)},
           {"Midaregami", new NEOTwewyItemData(1003,1003)},
           {"Namikuguri", new NEOTwewyItemData(1004,1004)},
           {"Fuchin", new NEOTwewyItemData(1005,1005)},
           {"Kurorushi", new NEOTwewyItemData(1006,1006)},
           {"Honebami", new NEOTwewyItemData(1007,1007)},
           {"Grizzly", new NEOTwewyItemData(1008,1008)},
           {"Onimaru", new NEOTwewyItemData(1009,1009)},
           {"Kitsunegasaki", new NEOTwewyItemData(1010,1010)},
           {"Yukimitsu", new NEOTwewyItemData(1011,1011)},
           {"Sayosamonji", new NEOTwewyItemData(1012,1012)},
           {"Aizen", new NEOTwewyItemData(1013,1013)},
           {"Spin Twinz", new NEOTwewyItemData(1014,1014)},
           {"Tsurumaru", new NEOTwewyItemData(1015,1015)},
           {"Reigetsu", new NEOTwewyItemData(1016,1016)},
           {"Jupiter of the Monkey II", new NEOTwewyItemData(1017,1017)},
           {"Hotaru", new NEOTwewyItemData(1018,1018)},
           {"Grin Reaper", new NEOTwewyItemData(1019,1019)},
           {"Grunge Punch", new NEOTwewyItemData(1020,1020)},
           {"Jungle King", new NEOTwewyItemData(1021,1021)},
           {"Primal Roar", new NEOTwewyItemData(1022,1022)},
           {"Mosh 'n' Mash", new NEOTwewyItemData(1023,1023)},
           {"Fangs of Ice", new NEOTwewyItemData(1024,1024)},
           {"Slashcicle", new NEOTwewyItemData(1025,1025)},
           {"Right Claw", new NEOTwewyItemData(1026,1026)},
           {"Wicked Howl", new NEOTwewyItemData(1027,1027)},
           {"Tigres Assemble!", new NEOTwewyItemData(1028,1028)},
           {"Rock 'n' Rock", new NEOTwewyItemData(1029,1029)},
           {"Crusher Rush", new NEOTwewyItemData(1030,1030)},
           {"Beringei", new NEOTwewyItemData(1031,1031)},
           {"Just Up Ahead", new NEOTwewyItemData(1032,1032)},
           {"Honor and Sacrifice", new NEOTwewyItemData(1033,1033)},
           {"All or Nothing", new NEOTwewyItemData(1034,1034)},
           {"One Day Closer", new NEOTwewyItemData(1035,1035)},
           {"Time Is Relative", new NEOTwewyItemData(1036,1036)},
           {"Got Your Back", new NEOTwewyItemData(1037,1037)},
           {"Take a Chance", new NEOTwewyItemData(1038,1038)},
           {"No Turning Back", new NEOTwewyItemData(1039,1039)},
           {"Trial Without Error", new NEOTwewyItemData(1040,1040)},
           {"Stinger", new NEOTwewyItemData(1041,1041)},
           {"No Plan Required", new NEOTwewyItemData(1042,1042)},
           {"Don't Be Shocked", new NEOTwewyItemData(1043,1043)},
           {"Cut Me Down", new NEOTwewyItemData(1044,1044)},
           {"Quench Your Thirst", new NEOTwewyItemData(1045,1045)},
           {"Try It Again", new NEOTwewyItemData(1046,1046)},
           {"Force Rounds", new NEOTwewyItemData(1047,1047)},
           {"Sugar Beam", new NEOTwewyItemData(1048,1048)},
           {"Nighty-Night Beam", new NEOTwewyItemData(1049,1049)},
           {"Glitter Beam", new NEOTwewyItemData(1050,1050)},
           {"Zip-Zap Beam", new NEOTwewyItemData(1051,1051)},
           {"Stylish Beam", new NEOTwewyItemData(1052,1052)},
           {"Lovebird Magnum", new NEOTwewyItemData(1053,1053)},
           {"Garbage Gatling", new NEOTwewyItemData(1054,1054)},
           {"Top Dog Gatling", new NEOTwewyItemData(1055,1055)},
           {"Icky Beam", new NEOTwewyItemData(1056,1056)},
           {"Frog", new NEOTwewyItemData(1057,1057)},
           {"Freestyle Launcher", new NEOTwewyItemData(1058,1058)},
           {"Lovely Launcher", new NEOTwewyItemData(1059,1059)},
           {"Cupid Launcher", new NEOTwewyItemData(1060,1060)},
           {"Cuddly Launcher", new NEOTwewyItemData(1061,1061)},
           {"Heartthrob Launcher", new NEOTwewyItemData(1062,1062)},
           {"Hobblin' Hippo", new NEOTwewyItemData(1063,1063)},
           {"croaky panic", new NEOTwewyItemData(1064,1064)},
           {"MONOCROW", new NEOTwewyItemData(1065,1065)},
           {"The Idol Within", new NEOTwewyItemData(1066,1066)},
           {"Be My Last", new NEOTwewyItemData(1067,1067)},
           {"All Burned Out", new NEOTwewyItemData(1068,1068)},
           {"Aspect of Truth", new NEOTwewyItemData(1069,1069)},
           {"Live Your Truth", new NEOTwewyItemData(1070,1070)},
           {"Grus", new NEOTwewyItemData(1071,1071)},
           {"Rapturous Rabbits", new NEOTwewyItemData(1072,1072)},
           {"Classical Cacophany", new NEOTwewyItemData(1073,1073)},
           {"Magical Metamorphosis", new NEOTwewyItemData(1074,1074)},
           {"Blizzard Bunny", new NEOTwewyItemData(1075,1075)},
           {"Frosty Friendship", new NEOTwewyItemData(1076,1076)},
           {"Stellar Self-Portrait", new NEOTwewyItemData(1077,1077)},
           {"Gorgeous Gemstone", new NEOTwewyItemData(1078,1078)},
           {"Black Hole Bunny", new NEOTwewyItemData(1079,1079)},
           {"The Great Magma Escape", new NEOTwewyItemData(1080,1080)},
           {"The Great Balloon Voyage", new NEOTwewyItemData(1081,1081)},
           {"The Fluffy Ovine Cloud", new NEOTwewyItemData(1082,1082)},
           {"The Lonely Space Warrior", new NEOTwewyItemData(1083,1083)},
           {"The Great Lunar View", new NEOTwewyItemData(1084,1084)},
           {"The Pyramids' Old Secret", new NEOTwewyItemData(1085,1085)},
           {"The Ever-Moving Machine", new NEOTwewyItemData(1086,1086)},
           {"Puffer", new NEOTwewyItemData(1087,1087)},
           {"Out of Your Mine", new NEOTwewyItemData(1088,1088)},
           {"Be of Two Mines", new NEOTwewyItemData(1089,1089)},
           {"Boom in the Night", new NEOTwewyItemData(1090,1090)},
           {"Chain Is Gonna Come", new NEOTwewyItemData(1091,1091)},
           {"Back on the Chain Bang", new NEOTwewyItemData(1092,1092)},
           {"Bad to the Bomb", new NEOTwewyItemData(1093,1093)},
           {"Snake in the Blast", new NEOTwewyItemData(1094,1094)},
           {"Bee in Your Bomb-et", new NEOTwewyItemData(1095,1095)},
           {"I Scream, U Scream!", new NEOTwewyItemData(1096,1096)},
           {"Bloom 4 U", new NEOTwewyItemData(1097,1097)},
           {"Takanosu", new NEOTwewyItemData(1098,1098)},
           {"Kumokiri", new NEOTwewyItemData(1099,1099)},
           {"Taikokane", new NEOTwewyItemData(1100,1100)},
           {"Kasen Kanesada", new NEOTwewyItemData(1101,1101)},
           {"Iwatoshi", new NEOTwewyItemData(1102,1102)},
           {"Omokage", new NEOTwewyItemData(1103,1103)},
           {"Wolf", new NEOTwewyItemData(1104,1104)},
           {"Thunder and Lightning", new NEOTwewyItemData(1105,1105)},
           {"Iris", new NEOTwewyItemData(1106,1106)},
           {"Caught in the Undertow", new NEOTwewyItemData(1107,1107)},
           {"Let the Rain Fall Down", new NEOTwewyItemData(1108,1108)},
           {"Taste of Poison Paradise", new NEOTwewyItemData(1109,1109)},
           {"Diamonds in the Sky", new NEOTwewyItemData(1110,1110)},
           {"All Comes Crashing Down", new NEOTwewyItemData(1111,1111)},
           {"What a Wicked Game", new NEOTwewyItemData(1112,1112)},
           {"Where I Break Free", new NEOTwewyItemData(1113,1113)},
           {"Born of Stormy Skies", new NEOTwewyItemData(1114,1114)},
           {"Lightning in My Hands", new NEOTwewyItemData(1115,1115)},
           {"In the Stars Tonight", new NEOTwewyItemData(1116,1116)},
           {"Blinded by the Light", new NEOTwewyItemData(1117,1117)},
           {"In My Misery", new NEOTwewyItemData(1118,1118)},
           {"Phoenix", new NEOTwewyItemData(1119,1119)},
           {"Joli becot", new NEOTwewyItemData(1120,1120)},
           {"Angelic Kick", new NEOTwewyItemData(1121,1121)},
           {"Gust of Gorgeous", new NEOTwewyItemData(1122,1122)},
           {"Wicked Wind", new NEOTwewyItemData(1123,1123)},
           {"Sistah Subwoofer", new NEOTwewyItemData(1124,1124)},
           {"Disco Divekick", new NEOTwewyItemData(1125,1125)},
           {"Soul Ablaze", new NEOTwewyItemData(1126,1126)},
           {"Killer Princess", new NEOTwewyItemData(1127,1127)},
           {"Leo Armo", new NEOTwewyItemData(1128,1128)},
           {"Marvelous Crash", new NEOTwewyItemData(1129,1129)},
           {"Crater's Kiss", new NEOTwewyItemData(1130,1130)},
           {"Cranberry Crystal", new NEOTwewyItemData(1131,1131)},
           {"Pink Matador", new NEOTwewyItemData(1132,1132)},
           {"Electric Manicure", new NEOTwewyItemData(1133,1133)},
           {"Bolt of Beauty", new NEOTwewyItemData(1134,1134)},
           {"Rex", new NEOTwewyItemData(1135,1135)},
           {"Cherry Bomb", new NEOTwewyItemData(1136,1136)},
           {"Jealous Rage", new NEOTwewyItemData(1137,1137)},
           {"Bad Romance", new NEOTwewyItemData(1138,1138)},
           {"Cold ConyxCony", new NEOTwewyItemData(1139,1139)},
           {"Glacial Getaway", new NEOTwewyItemData(1140,1140)},
           {"Polar Princess", new NEOTwewyItemData(1141,1141)},
           {"Creepy Crystal", new NEOTwewyItemData(1142,1142)},
           {"Velvet Vampire", new NEOTwewyItemData(1143,1143)},
           {"Calamitous Candle", new NEOTwewyItemData(1144,1144)},
           {"Berangere Lapin", new NEOTwewyItemData(1145,1145)},
           {"Gregoire Lapin", new NEOTwewyItemData(1146,1146)},
           {"Popguin", new NEOTwewyItemData(1147,1147)},
           {"Topo the Generous", new NEOTwewyItemData(1148,1148)},
           {"Once Upon a Dream", new NEOTwewyItemData(1149,1149)},
           {"Music of the Woods", new NEOTwewyItemData(1150,1150)},
           {"Mom's Secret Ingredient", new NEOTwewyItemData(1151,1151)},
           {"A Mysterious Gift", new NEOTwewyItemData(1152,1152)},
           {"The World Within", new NEOTwewyItemData(1153,1153)},
           {"Topo the Ingenious", new NEOTwewyItemData(1154,1154)},
           {"My Precious Moments", new NEOTwewyItemData(1155,1155)},
           {"Topo the Beloved", new NEOTwewyItemData(1156,1156)},
           {"ShoGun - Void", new NEOTwewyItemData(1157,1157)},
           {"ManjuSage - Void", new NEOTwewyItemData(1158,1158)},
           {"EnJo - Blaze", new NEOTwewyItemData(1159,1159)},
           {"KoYo - Blaze", new NEOTwewyItemData(1160,1160)},
           {"Tsubaki - Frost", new NEOTwewyItemData(1161,1161)},
           {"HiGan - Frost", new NEOTwewyItemData(1162,1162)},
           {"InaZuma - Surge", new NEOTwewyItemData(1163,1163)},
           {"RaiJin - Surge", new NEOTwewyItemData(1164,1164)},
           {"Doku Doku Panic", new NEOTwewyItemData(1165,1165)},
           {"KeiRyu - Epoch", new NEOTwewyItemData(1166,1166)},
           {"RyuGu - Void", new NEOTwewyItemData(1167,1167)},
           {"HanaDoki - Void", new NEOTwewyItemData(1168,1168)},
           {"Slitherin' Snake", new NEOTwewyItemData(1169,1169)},
           {"HoGyoku - Gleam", new NEOTwewyItemData(1170,1170)},
           {"Jelly", new NEOTwewyItemData(1171,1171)},
           {"Righteous Rabbit", new NEOTwewyItemData(1172,1172)},
           {"Brooding Bunny", new NEOTwewyItemData(1173,1173)},
           {"Ring-a-Ling", new NEOTwewyItemData(1174,1174)},
           {"Flyin' High", new NEOTwewyItemData(1175,1175)},
           {"MelanconyxMelancony", new NEOTwewyItemData(1176,1176)},
           {"ConyxCony", new NEOTwewyItemData(1177,1177)},
           {"Seraphic Snow", new NEOTwewyItemData(1178,1178)},
           {"Raven", new NEOTwewyItemData(1179,1179)},
           {"Balloon Trip", new NEOTwewyItemData(1180,1180)},
           {"Riled-Up Ribbon", new NEOTwewyItemData(1181,1181)},
           {"Topo the Talented", new NEOTwewyItemData(1182,1182)},
           {"Catch a Wave", new NEOTwewyItemData(1183,1183)},
           {"Kappa Panic", new NEOTwewyItemData(1184,1184)},
           {"A Forlorn Treasure", new NEOTwewyItemData(1185,1185)},
           {"Cave of Secrets", new NEOTwewyItemData(1186,1186)},
           {"In the Snipeline", new NEOTwewyItemData(1187,1187)},
           {"Don't Miss Your Shot", new NEOTwewyItemData(1188,1188)},
           {"Any Way You Snipe It", new NEOTwewyItemData(1189,1189)},
           {"garagara", new NEOTwewyItemData(1190,1190)},
           {"Shot in the Dank", new NEOTwewyItemData(1191,1191)},
           {"What Can Never Be", new NEOTwewyItemData(1192,1192)},
           {"Stuck in the Middle", new NEOTwewyItemData(1193,1193)},
           {"Time in a Bottle", new NEOTwewyItemData(1194,1194)},
           {"Stay Gold", new NEOTwewyItemData(1195,1195)},
           {"Stay Beautiful", new NEOTwewyItemData(1196,1196)},
           {"Let the Storm Rage On", new NEOTwewyItemData(1197,1197)},
           {"SuiGen - Void", new NEOTwewyItemData(1198,1198)},
           {"KoCho - Void", new NEOTwewyItemData(1199,1199)},
           {"ShiDare - Shade", new NEOTwewyItemData(1200,1200)},
           {"Tsuzumi - Echo", new NEOTwewyItemData(1201,1201)},
           {"Shiba", new NEOTwewyItemData(1202,1202)},
           {"Let's Have Fungis!", new NEOTwewyItemData(1203,1203)},
           {"Fuel to the Fire", new NEOTwewyItemData(1204,1204)},
           {"Fire in the Belly", new NEOTwewyItemData(1205,1205)},
           {"Ifs, Ands, or Bolts", new NEOTwewyItemData(1206,1206)},
           {"Sparks Will Fly", new NEOTwewyItemData(1207,1207)},
           {"AraUmi - Gale", new NEOTwewyItemData(1208,1208)},
           {"FuJin - Gale", new NEOTwewyItemData(1209,1209)},
           {"IroGoi - Shift", new NEOTwewyItemData(1210,1210)},
           {"ShoRyu - Gleam", new NEOTwewyItemData(1211,1211)},
           {"The Prismatic Princess", new NEOTwewyItemData(1212,1212)},
           {"The Benevolent King", new NEOTwewyItemData(1213,1213)},
           {"Top o' Topo", new NEOTwewyItemData(1214,1214)},
           {"Petals of Love", new NEOTwewyItemData(1215,1215)},
           {"Topo the Adventurous", new NEOTwewyItemData(1216,1216)},
           {"Fairytale Memories", new NEOTwewyItemData(1217,1217)},
           {"Topo the Famished", new NEOTwewyItemData(1218,1218)},
           {"The Enchanted Baker", new NEOTwewyItemData(1219,1219)},
           {"An Inseparable Pair", new NEOTwewyItemData(1220,1220)},
           {"Hammond's New Home", new NEOTwewyItemData(1221,1221)},
           {"Mr. Mew", new NEOTwewyItemData(1222,1222)},
           {"KaChu - Blaze", new NEOTwewyItemData(1223,1223)},
           {"AkaFuji - Blaze", new NEOTwewyItemData(1224,1224)},
           {"Firestorm", new NEOTwewyItemData(1225,1225)},
           {"GoKa - Blaze", new NEOTwewyItemData(1226,1226)},
           {"Notice Me Lightning", new NEOTwewyItemData(1227,1227)},
           {"Oh Em Gee Lightning", new NEOTwewyItemData(1228,1228)},
           {"Trendy Tornado", new NEOTwewyItemData(1229,1229)},
           {"Giddy Graviton", new NEOTwewyItemData(1230,1230)},
           {"Good Mood Graviton", new NEOTwewyItemData(1231,1231)},
           {"Relative Absoluteness", new NEOTwewyItemData(1232,1232)},
           {"Pachy", new NEOTwewyItemData(1233,1233)},
           {"A Day Off Outside", new NEOTwewyItemData(1234,1234)},
           {"The Cozy Hilltop Windmill", new NEOTwewyItemData(1235,1235)},
           {"The Breezy Ovine Wind", new NEOTwewyItemData(1236,1236)},
           {"The Ever-Arctic Treasure", new NEOTwewyItemData(1237,1237)},
           {"A Moonlit Night Inside", new NEOTwewyItemData(1238,1238)},
           {"The Woolly Triple Axel", new NEOTwewyItemData(1239,1239)},
           {"Cursed Croaker", new NEOTwewyItemData(1240,1240)},
           {"Roly Poly Cricket", new NEOTwewyItemData(1241,1241)},
           {"Thirsty Frog", new NEOTwewyItemData(1242,1242)},
           {"Golden Kappa Panic", new NEOTwewyItemData(1243,1243)},
           {"Snap Crackle Popcorn", new NEOTwewyItemData(1244,1244)},
           {"Sunny Side Skillet", new NEOTwewyItemData(1245,1245)},
           {"A Tasty Ovine Snack", new NEOTwewyItemData(1246,1246)},
           {"The Gentle Airplane Pilot", new NEOTwewyItemData(1247,1247)},
           {"The Song of Friendship", new NEOTwewyItemData(1248,1248)},
           {"The Woolly Jazz Player", new NEOTwewyItemData(1249,1249)},
           {"Back to the Ewe-ture", new NEOTwewyItemData(1250,1250)},
           {"Shark", new NEOTwewyItemData(1251,1251)},
           {"Chef Amphibie", new NEOTwewyItemData(1252,1252)},
           {"Star Quarterback", new NEOTwewyItemData(1253,1253)},
           {"Dine 'n' Dash", new NEOTwewyItemData(1254,1254)},
           {"Bolt Boar", new NEOTwewyItemData(1255,1255)},
           {"Mr. Fangman", new NEOTwewyItemData(1256,1256)},
           {"Burnin' Boar", new NEOTwewyItemData(1257,1257)},
           {"HOG FANG", new NEOTwewyItemData(1258,1258)},
           {"Big Bang Boar", new NEOTwewyItemData(1259,1259)},
           {"Cervus", new NEOTwewyItemData(1260,1260)},
           {"UFO Rescue", new NEOTwewyItemData(1261,1261)},
           {"Tigre PUNKS", new NEOTwewyItemData(1262,1262)},
           {"Bright Chord", new NEOTwewyItemData(1263,1263)},
           {"Bootleg Tune", new NEOTwewyItemData(1264,1264)},
           {"Discordance", new NEOTwewyItemData(1265,1265)},
           {"Maiden Beat", new NEOTwewyItemData(1266,1266)},
           {"Aw, That Shucks!", new NEOTwewyItemData(1267,1267)},
           {"Headliner", new NEOTwewyItemData(1268,1268)},
           {"Runaway Rocket", new NEOTwewyItemData(1269,1269)},
           {"Clawed Guardian", new NEOTwewyItemData(1270,1270)},
           {"HOG Healer", new NEOTwewyItemData(1271,1271)},
           {"Rip-Roarin' Red", new NEOTwewyItemData(1272,1272)},
           {"Never Too Young", new NEOTwewyItemData(1273,1273)},
           {"Lost in Space", new NEOTwewyItemData(1274,1274)},
           {"Rainbow Route 66", new NEOTwewyItemData(1275,1275)},
           {"Hogway to Heaven", new NEOTwewyItemData(1276,1276)},
           {"Heartful Hot Dog", new NEOTwewyItemData(1277,1277)},
           {"Rhino", new NEOTwewyItemData(1278,1278)},
           {"FANG Defender", new NEOTwewyItemData(1279,1279)},
           {"Watch Your Step", new NEOTwewyItemData(1280,1280)},
           {"You Can Overcome", new NEOTwewyItemData(1281,1281)},
           {"Look Out Below", new NEOTwewyItemData(1282,1282)},
           {"Absolute Relativity", new NEOTwewyItemData(1283,1283)},
           {"Pig", new NEOTwewyItemData(1284,1284)},
           {"Seductive Snare", new NEOTwewyItemData(1285,1285)},
           {"Deadly Fragrance", new NEOTwewyItemData(1286,1286)},
           {"A Drawn Conclusion", new NEOTwewyItemData(1287,1287)},
           {"Gravving at Straws", new NEOTwewyItemData(1288,1288)},
           {"Leon", new NEOTwewyItemData(1289,1289)},
           {"Tenka Juzumaru", new NEOTwewyItemData(1290,1290)},
           {"Tenka Mikazuki", new NEOTwewyItemData(1291,1291)},
           {"Coochy-Coochy-Coo", new NEOTwewyItemData(1292,1292)},
           {"Black Cat Crush", new NEOTwewyItemData(1293,1293)},
           {"Black Cat Cards", new NEOTwewyItemData(1294,1294)},
           {"Black Cat Comet", new NEOTwewyItemData(1295,1295)},
           {"Black Cat Burst", new NEOTwewyItemData(1296,1296)},
           {"Black Cat Blades", new NEOTwewyItemData(1297,1297)},
           {"Black Cat Burn", new NEOTwewyItemData(1298,1298)},
           {"St. Ver's Uppercut", new NEOTwewyItemData(1299,1299)},
           {"St. Aestas' Shrapnel", new NEOTwewyItemData(1300,1300)},
           {"St. Autumnus' Strike", new NEOTwewyItemData(1301,1301)},
           {"St. Hiems' Shotgun", new NEOTwewyItemData(1302,1302)},
           {"Charge Punch E", new NEOTwewyItemData(1303,1303)},
           {"Snare Trap E", new NEOTwewyItemData(1304,1304)},
           {"Just Keep Swimmin'!", new NEOTwewyItemData(1305,1305)},
           {"What a Shock!", new NEOTwewyItemData(1306,1306)},
           {"Stop the Music!", new NEOTwewyItemData(1307,1307)},
           {"Thanks Very Mochi!", new NEOTwewyItemData(1308,1308)},
           {"Holy Guacamole!", new NEOTwewyItemData(1309,1309)},
           {"Exercisin' Gator", new NEOTwewyItemData(1310,1310)},
           {"Handstandin' Panda", new NEOTwewyItemData(1311,1311)},
           {"Archipelago", new NEOTwewyItemData(5000,5000)},
           {"5 Yen", new NEOTwewyItemData(5001,5001)},
           {"10 Yen", new NEOTwewyItemData(5002,5002)},
           {"50 Yen", new NEOTwewyItemData(5003,5003)},
           {"100 Yen", new NEOTwewyItemData(5004,5004)},
           {"500 Yen", new NEOTwewyItemData(5005,5005)},
           {"1000 Yen", new NEOTwewyItemData(5006,5006)},
           {"5000 Yen", new NEOTwewyItemData(5007,5007)},
           {"10000 Yen", new NEOTwewyItemData(5008,5008)},
           {"100000 Yen", new NEOTwewyItemData(5009,5009)},
           {"Scarletite", new NEOTwewyItemData(5100,5100)},
           {"Rare Metal", new NEOTwewyItemData(5101,5101)},
           {"Tektite", new NEOTwewyItemData(5102,5102)},
           {"Adamantite", new NEOTwewyItemData(5103,5103)},
           {"Orichalcum", new NEOTwewyItemData(5104,5104)},
           {"Shadow Matter", new NEOTwewyItemData(5105,5105)},
           {"Dark Matter", new NEOTwewyItemData(5106,5106)},
           {"Axion", new NEOTwewyItemData(5107,5107)},
           {"Dilaton", new NEOTwewyItemData(5108,5108)},
           {"Dibaryon", new NEOTwewyItemData(5109,5109)},
           {"Sfermion", new NEOTwewyItemData(5110,5110)},
           {"Legendary Headphones", new NEOTwewyItemData(10000,10000, drop_rate: 5)},
           {"Legendary Tank Top", new NEOTwewyItemData(10001,10001)},
           {"Legendary Shorts", new NEOTwewyItemData(10002,10002)},
           {"Legendary Sneakers", new NEOTwewyItemData(10003,10003)},
           {"Legendary Music Player", new NEOTwewyItemData(10004,10004)},
           {"Flower Headband", new NEOTwewyItemData(10100,10100)},
           {"Ribbon Headband", new NEOTwewyItemData(10101,10101)},
           {"Topo Hat", new NEOTwewyItemData(10102,10102)},
           {"Romantic Blouse", new NEOTwewyItemData(10103,10103)},
           {"Fluffy Sweater", new NEOTwewyItemData(10104,10104)},
           {"Top o' Topo T-Shirt", new NEOTwewyItemData(10105,10105)},
           {"Flowy Tulle Skirt", new NEOTwewyItemData(10106,10106)},
           {"Cropped Pants", new NEOTwewyItemData(10107,10107)},
           {"Tasteful Dress", new NEOTwewyItemData(10108,10108)},
           {"Marine Dress", new NEOTwewyItemData(10109,10109)},
           {"Ribbon Pumps", new NEOTwewyItemData(10110,10110)},
           {"Frilly Sandals", new NEOTwewyItemData(10111,10111)},
           {"Comfy Loafers", new NEOTwewyItemData(10112,10112)},
           {"Ribbon Bag", new NEOTwewyItemData(10113,10113)},
           {"Modest Tote Bag", new NEOTwewyItemData(10114,10114)},
           {"Cozy Cardigan", new NEOTwewyItemData(10115,10115)},
           {"Airy Skirt", new NEOTwewyItemData(10116,10116)},
           {"Flower Scrunchie", new NEOTwewyItemData(10117,10117)},
           {"Dazzling Denim Cap", new NEOTwewyItemData(10200,10200)},
           {"Cattle Print Hat", new NEOTwewyItemData(10201,10201)},
           {"Cattle Print-Belted Cap", new NEOTwewyItemData(10202,10202)},
           {"Denim Jacket", new NEOTwewyItemData(10203,10203)},
           {"Grim Cardigan", new NEOTwewyItemData(10204,10204)},
           {"Open-Shoulder Top", new NEOTwewyItemData(10205,10205)},
           {"Lacy Bustier", new NEOTwewyItemData(10206,10206)},
           {"Shredded Jeans", new NEOTwewyItemData(10207,10207)},
           {"Marble Jeans", new NEOTwewyItemData(10208,10208)},
           {"Leather Miniskirt", new NEOTwewyItemData(10209,10209)},
           {"Pink Frilled Skort", new NEOTwewyItemData(10210,10210)},
           {"Trendy Two-Piece", new NEOTwewyItemData(10211,10211)},
           {"Sparkling Sandals", new NEOTwewyItemData(10212,10212)},
           {"Lace-up Knee-High Boots", new NEOTwewyItemData(10213,10213)},
           {"Rouge Ruched Boots", new NEOTwewyItemData(10214,10214)},
           {"Leather Shoes", new NEOTwewyItemData(10215,10215)},
           {"Shimmering Phone Case", new NEOTwewyItemData(10216,10216)},
           {"Pink Press-On Nails", new NEOTwewyItemData(10217,10217)},
           {"Golden Lighter", new NEOTwewyItemData(10218,10218)},
           {"Pink Sunglasses", new NEOTwewyItemData(10219,10219)},
           {"Red Mohawk Set", new NEOTwewyItemData(10300,10300)},
           {"Studded Tiger Cap", new NEOTwewyItemData(10301,10301)},
           {"Studded Leather Cap", new NEOTwewyItemData(10302,10302)},
           {"Tiger Mohawk Set", new NEOTwewyItemData(10303,10303)},
           {"Biker Jacket", new NEOTwewyItemData(10304,10304)},
           {"Patched Biker Jacket", new NEOTwewyItemData(10305,10305)},
           {"Red Biker Vest", new NEOTwewyItemData(10306,10306)},
           {"Tiger Biker Vest", new NEOTwewyItemData(10307,10307)},
           {"Red Plaid Coat", new NEOTwewyItemData(10308,10308)},
           {"White Linen Shirt", new NEOTwewyItemData(10309,10309)},
           {"Bondage Pants", new NEOTwewyItemData(10310,10310)},
           {"Skirted Bondage Pants", new NEOTwewyItemData(10311,10311)},
           {"Bondage Shorts", new NEOTwewyItemData(10312,10312)},
           {"Plaid Pants", new NEOTwewyItemData(10313,10313)},
           {"Studded Boots", new NEOTwewyItemData(10314,10314)},
           {"White Creepers", new NEOTwewyItemData(10315,10315)},
           {"Tiger Creepers", new NEOTwewyItemData(10316,10316)},
           {"Belted Boots", new NEOTwewyItemData(10317,10317)},
           {"Spiked Wristband", new NEOTwewyItemData(10318,10318)},
           {"Spiked Choker", new NEOTwewyItemData(10319,10319)},
           {"Mini Shoulder Bag", new NEOTwewyItemData(10320,10320)},
           {"Tiger Backpack", new NEOTwewyItemData(10321,10321)},
           {"Peach Blossom", new NEOTwewyItemData(10400,10400)},
           {"Iberis", new NEOTwewyItemData(10401,10401)},
           {"Scarlet Sage", new NEOTwewyItemData(10402,10402)},
           {"Viola", new NEOTwewyItemData(10403,10403, drop_rate: 1)},
           {"Black Lily", new NEOTwewyItemData(10404,10404)},
           {"Baby's Breath", new NEOTwewyItemData(10405,10405)},
           {"Calla Lily", new NEOTwewyItemData(10406,10406)},
           {"Black Camellia", new NEOTwewyItemData(10407,10407)},
           {"Petunia", new NEOTwewyItemData(10408,10408)},
           {"Hollyhock", new NEOTwewyItemData(10409,10409)},
           {"Clover", new NEOTwewyItemData(10410,10410)},
           {"Hyacinth", new NEOTwewyItemData(10411,10411)},
           {"Buttercup", new NEOTwewyItemData(10412,10412)},
           {"Canna Lily", new NEOTwewyItemData(10413,10413)},
           {"Dahlia", new NEOTwewyItemData(10414,10414)},
           {"Deadly Nightshade", new NEOTwewyItemData(10415,10415)},
           {"Bougainvillea", new NEOTwewyItemData(10416,10416)},
           {"Anthurium", new NEOTwewyItemData(10417,10417)},
           {"Peony", new NEOTwewyItemData(10418,10418)},
           {"Blue Rose", new NEOTwewyItemData(10419,10419)},
           {"Baby Rose", new NEOTwewyItemData(10420,10420, drop_rate: 15)},
           {"Black Rose", new NEOTwewyItemData(10421,10421, drop_rate: 20)},
           {"Raven Blossom", new NEOTwewyItemData(10500,10500)},
           {"Hollyhock Blossom", new NEOTwewyItemData(10501,10501)},
           {"Cornflower Hemp", new NEOTwewyItemData(10502,10502)},
           {"Sakura on Straw", new NEOTwewyItemData(10503,10503)},
           {"Cobalt Bishamon", new NEOTwewyItemData(10504,10504)},
           {"Black-Scarlet Blossom", new NEOTwewyItemData(10505,10505)},
           {"Shaded Chrysanthemum", new NEOTwewyItemData(10506,10506)},
           {"Lapis Chrysanthemum", new NEOTwewyItemData(10507,10507)},
           {"Golden Sparrow", new NEOTwewyItemData(10508,10508)},
           {"Flowing Indigo", new NEOTwewyItemData(10509,10509)},
           {"Flowing Silver", new NEOTwewyItemData(10510,10510)},
           {"Porcelain Blossom", new NEOTwewyItemData(10511,10511)},
           {"Violet-Ebony Foxglove", new NEOTwewyItemData(10512,10512)},
           {"Crimson Sand Blossom", new NEOTwewyItemData(10513,10513)},
           {"Maiden Blossom", new NEOTwewyItemData(10514,10514)},
           {"Gilded Bamboo", new NEOTwewyItemData(10515,10515, drop_rate: 5)},
           {"Flaming Blossom", new NEOTwewyItemData(10516,10516)},
           {"Oversized Beanie", new NEOTwewyItemData(10600,10600, drop_rate: 1)},
           {"Cloth Headband", new NEOTwewyItemData(10601,10601)},
           {"Turquoise Headband", new NEOTwewyItemData(10602,10602)},
           {"Bohemian T-Shirt", new NEOTwewyItemData(10603,10603)},
           {"Bohemian Pullover", new NEOTwewyItemData(10604,10604)},
           {"Poncho", new NEOTwewyItemData(10605,10605)},
           {"Cloak", new NEOTwewyItemData(10606,10606)},
           {"Bohemian Pants", new NEOTwewyItemData(10607,10607)},
           {"Harem Pants", new NEOTwewyItemData(10608,10608)},
           {"Bohemian Skirt", new NEOTwewyItemData(10609,10609)},
           {"Hippie Overalls", new NEOTwewyItemData(10610,10610)},
           {"Hippie Dress", new NEOTwewyItemData(10611,10611)},
           {"Bohemian Dress", new NEOTwewyItemData(10612,10612)},
           {"Bohemian Sandals", new NEOTwewyItemData(10613,10613)},
           {"Beaded Sandals", new NEOTwewyItemData(10614,10614)},
           {"Bohemian Slip-ons", new NEOTwewyItemData(10615,10615)},
           {"Moccasin Boots", new NEOTwewyItemData(10616,10616)},
           {"Turquoise Necklace", new NEOTwewyItemData(10617,10617)},
           {"Turquoise Bracelet", new NEOTwewyItemData(10618,10618)},
           {"Hippie Shoulder Bag", new NEOTwewyItemData(10619,10619, drop_rate: 5)},
           {"Compagno", new NEOTwewyItemData(10700,10700)},
           {"Galassia", new NEOTwewyItemData(10701,10701, drop_rate: 3)},
           {"Bellezza suprema", new NEOTwewyItemData(10702,10702)},
           {"Onore", new NEOTwewyItemData(10703,10703)},
           {"Tradizione", new NEOTwewyItemData(10704,10704)},
           {"Rispetto", new NEOTwewyItemData(10705,10705)},
           {"Innovazione", new NEOTwewyItemData(10706,10706)},
           {"Inimitabile", new NEOTwewyItemData(10707,10707)},
           {"Notte romantica", new NEOTwewyItemData(10708,10708)},
           {"Futuro", new NEOTwewyItemData(10709,10709)},
           {"Infinito", new NEOTwewyItemData(10710,10710)},
           {"Sentiero", new NEOTwewyItemData(10711,10711, drop_rate: 5)},
           {"Vacanza", new NEOTwewyItemData(10712,10712)},
           {"Denaro e potere", new NEOTwewyItemData(10713,10713)},
           {"Amore e desiderio", new NEOTwewyItemData(10714,10714)},
           {"Pigliatutto", new NEOTwewyItemData(10715,10715)},
           {"Fiore di cristallo", new NEOTwewyItemData(10716,10716, drop_rate: 5)},
           {"Bucket Hat", new NEOTwewyItemData(10800,10800)},
           {"Hair Brooch", new NEOTwewyItemData(10801,10801)},
           {"Sheepy T-Shirt", new NEOTwewyItemData(10802,10802)},
           {"Polo Shirt", new NEOTwewyItemData(10803,10803)},
           {"Turtleneck Sweater", new NEOTwewyItemData(10804,10804)},
           {"White Shirt", new NEOTwewyItemData(10805,10805)},
           {"Down Jacket", new NEOTwewyItemData(10806,10806)},
           {"Chinos", new NEOTwewyItemData(10807,10807)},
           {"Corduroy Pants", new NEOTwewyItemData(10808,10808)},
           {"Knee-Length Skirt", new NEOTwewyItemData(10809,10809)},
           {"Wrap Skirt", new NEOTwewyItemData(10810,10810)},
           {"Shirt Dress", new NEOTwewyItemData(10811,10811)},
           {"Strapped Pumps", new NEOTwewyItemData(10812,10812)},
           {"Slip-ons", new NEOTwewyItemData(10813,10813)},
           {"Formal Bag", new NEOTwewyItemData(10814,10814)},
           {"Wool Scarf", new NEOTwewyItemData(10815,10815, drop_rate: 5)},
           {"Waterproof Hat", new NEOTwewyItemData(10900,10900)},
           {"Peacock Cap", new NEOTwewyItemData(10901,10901)},
           {"Bodhidharma Tank Top", new NEOTwewyItemData(10902,10902)},
           {"Varuna T-Shirt", new NEOTwewyItemData(10903,10903)},
           {"Amitabha Windbreaker", new NEOTwewyItemData(10904,10904)},
           {"Virupaksa Hoodie", new NEOTwewyItemData(10905,10905)},
           {"Maitreya Jersey", new NEOTwewyItemData(10906,10906)},
           {"Vaisravana Jacket", new NEOTwewyItemData(10907,10907)},
           {"Lightning Shorts", new NEOTwewyItemData(10908,10908)},
           {"Skanda Sweatpants", new NEOTwewyItemData(10909,10909)},
           {"Kumbhira Sweatpants", new NEOTwewyItemData(10910,10910)},
           {"Yama Sweatpants", new NEOTwewyItemData(10911,10911)},
           {"Om Sneakers", new NEOTwewyItemData(10912,10912)},
           {"Gekirin Sneakers", new NEOTwewyItemData(10913,10913)},
           {"Kshana Sneakers", new NEOTwewyItemData(10914,10914)},
           {"Samsara Sneakers", new NEOTwewyItemData(10915,10915)},
           {"Karma Shoulder Bag", new NEOTwewyItemData(10916,10916)},
           {"Naraka Rucksack", new NEOTwewyItemData(10917,10917)},
           {"Monochrome Cap", new NEOTwewyItemData(11000,11000)},
           {"Monochrome Beanie", new NEOTwewyItemData(11001,11001)},
           {"Monochrome T-Shirt", new NEOTwewyItemData(11002,11002)},
           {"Monochrome Jacket", new NEOTwewyItemData(11003,11003)},
           {"Monochrome Hoodie", new NEOTwewyItemData(11004,11004)},
           {"Criss Cross Tank Top", new NEOTwewyItemData(11005,11005)},
           {"Sarouel Pants", new NEOTwewyItemData(11006,11006)},
           {"Monochrome Shorts", new NEOTwewyItemData(11007,11007)},
           {"Sporty Miniskirt", new NEOTwewyItemData(11008,11008)},
           {"Sporty Dress", new NEOTwewyItemData(11009,11009)},
           {"Leather Sneakers", new NEOTwewyItemData(11010,11010)},
           {"Sneaker Sandals", new NEOTwewyItemData(11011,11011)},
           {"Sneaker Boots", new NEOTwewyItemData(11012,11012)},
           {"Monochrome Watch", new NEOTwewyItemData(11013,11013)},
           {"Dog Tags", new NEOTwewyItemData(11014,11014)},
           {"Sling Bag", new NEOTwewyItemData(11015,11015, drop_rate: 5)},
           {"Mask", new NEOTwewyItemData(11016,11016)},
           {"High-Class Hat", new NEOTwewyItemData(11100,11100, drop_rate: 3)},
           {"Straw Hat", new NEOTwewyItemData(11101,11101)},
           {"Cute Camisole", new NEOTwewyItemData(11102,11102)},
           {"Crossover Cardigan", new NEOTwewyItemData(11103,11103)},
           {"Chesterfield Coat", new NEOTwewyItemData(11104,11104)},
           {"Tailored Jacket", new NEOTwewyItemData(11105,11105)},
           {"Striped T-Shirt", new NEOTwewyItemData(11106,11106)},
           {"Dandy Dress Shirt", new NEOTwewyItemData(11107,11107)},
           {"White Jeans", new NEOTwewyItemData(11108,11108)},
           {"Flared Skirt", new NEOTwewyItemData(11109,11109)},
           {"Black Jeans", new NEOTwewyItemData(11110,11110)},
           {"Comfy Overalls", new NEOTwewyItemData(11111,11111)},
           {"Delightful Dress", new NEOTwewyItemData(11112,11112)},
           {"Angelic Dress", new NEOTwewyItemData(11113,11113)},
           {"Lovely Dress", new NEOTwewyItemData(11114,11114)},
           {"Minimalistic Mules", new NEOTwewyItemData(11115,11115)},
           {"PVC Pumps", new NEOTwewyItemData(11116,11116)},
           {"Chukka Boots", new NEOTwewyItemData(11117,11117)},
           {"Standard Tie", new NEOTwewyItemData(11118,11118)},
           {"Knit Tie", new NEOTwewyItemData(11119,11119)},
           {"Flat-Brim Snapback", new NEOTwewyItemData(11200,11200)},
           {"Baseball Cap", new NEOTwewyItemData(11201,11201)},
           {"Faux-Vintage Beanie", new NEOTwewyItemData(11202,11202, drop_rate: 5)},
           {"Wired Hairband", new NEOTwewyItemData(11203,11203)},
           {"Down Vest", new NEOTwewyItemData(11204,11204)},
           {"Pullover Hoodie", new NEOTwewyItemData(11205,11205)},
           {"Printed T-Shirt", new NEOTwewyItemData(11206,11206)},
           {"Flannel Shirt", new NEOTwewyItemData(11207,11207)},
           {"M-1951 Field Jacket", new NEOTwewyItemData(11208,11208)},
           {"Faux-Vintage Jacket", new NEOTwewyItemData(11209,11209)},
           {"Cuffed Jeans", new NEOTwewyItemData(11210,11210)},
           {"Vintage Ripped Jeans", new NEOTwewyItemData(11211,11211)},
           {"Camo Cargo Pants", new NEOTwewyItemData(11212,11212)},
           {"Tight Denim Skirt", new NEOTwewyItemData(11213,11213)},
           {"Denim Shirt Dress", new NEOTwewyItemData(11214,11214)},
           {"Work Boots", new NEOTwewyItemData(11215,11215)},
           {"High-top Sneakers", new NEOTwewyItemData(11216,11216)},
           {"Low-top Sneakers", new NEOTwewyItemData(11217,11217)},
           {"Patched-up Sneakers", new NEOTwewyItemData(11218,11218)},
           {"Chain Necklace", new NEOTwewyItemData(11219,11219)},
           {"Wallet Chain", new NEOTwewyItemData(11220,11220)},
           {"Sunglasses", new NEOTwewyItemData(11221,11221)},
           {"Retroesque Boom Box", new NEOTwewyItemData(11222,11222)},
           {"Denim Cap", new NEOTwewyItemData(11300,11300)},
           {"Beret", new NEOTwewyItemData(11301,11301)},
           {"Buckle Sleeve Shirt", new NEOTwewyItemData(11302,11302)},
           {"Zippered Shirt", new NEOTwewyItemData(11303,11303)},
           {"Off-the-Shoulder Top", new NEOTwewyItemData(11304,11304)},
           {"Shirt Jacket", new NEOTwewyItemData(11305,11305)},
           {"Denim Micro-Miniskirt", new NEOTwewyItemData(11306,11306)},
           {"Asymmetrical Miniskirt", new NEOTwewyItemData(11307,11307)},
           {"Frayed Cargo Pants", new NEOTwewyItemData(11308,11308)},
           {"Asymmetrical Jeans", new NEOTwewyItemData(11309,11309)},
           {"Bell-Sleeved Two-Piece", new NEOTwewyItemData(11310,11310)},
           {"Jumpsuit", new NEOTwewyItemData(11311,11311)},
           {"Ankle Boots", new NEOTwewyItemData(11312,11312)},
           {"Mid-Calf Boots", new NEOTwewyItemData(11313,11313)},
           {"Fishnet Socks", new NEOTwewyItemData(11314,11314)},
           {"Hip Pack", new NEOTwewyItemData(11315,11315)},
           {"Mr. Mew Hoodie", new NEOTwewyItemData(11316,11316)},
           {"Mr. Mew Phone Case", new NEOTwewyItemData(11317,11317)},
           {"Mr. Mew Pouch", new NEOTwewyItemData(11318,11318)},
           {"Rainbow Afro Wig", new NEOTwewyItemData(11400,11400)},
           {"Samurai Wig", new NEOTwewyItemData(11401,11401)},
           {"Bunny Maid Hairband", new NEOTwewyItemData(11402,11402)},
           {"Space Kitty T-Shirt", new NEOTwewyItemData(11403,11403)},
           {"Christmassy Coat", new NEOTwewyItemData(11404,11404)},
           {"Ribbit Rubber Ring", new NEOTwewyItemData(11405,11405)},
           {"Christmassy Pants", new NEOTwewyItemData(11406,11406)},
           {"Maid Costume", new NEOTwewyItemData(11407,11407)},
           {"Ninja Costume", new NEOTwewyItemData(11408,11408)},
           {"Stilts", new NEOTwewyItemData(11409,11409)},
           {"Roller Skates", new NEOTwewyItemData(11410,11410)},
           {"Half-Hearted Summer Gift", new NEOTwewyItemData(11411,11411, drop_rate: 5)},
           {"Schnoz Spectacles", new NEOTwewyItemData(11412,11412)},
           {"Tomonami's Blade", new NEOTwewyItemData(11413,11413)},
           {"B.H.C.C Panama Hat", new NEOTwewyItemData(11500,11500)},
           {"B.H.C.C Baseball Cap", new NEOTwewyItemData(11501,11501)},
           {"B.H.C.C T-Shirt", new NEOTwewyItemData(11502,11502)},
           {"B.H.C.C Biker Jacket", new NEOTwewyItemData(11503,11503)},
           {"B.H.C.C Leather Pants", new NEOTwewyItemData(11504,11504)},
           {"B.H.C.C Shorts", new NEOTwewyItemData(11505,11505)},
           {"B.H.C.C Shoes", new NEOTwewyItemData(11506,11506)},
           {"B.H.C.C Side Gore Boots", new NEOTwewyItemData(11507,11507)},
           {"B.H.C.C Tote Bag", new NEOTwewyItemData(11508,11508)},
           {"FP", new NEOTwewyItemData(30000,30000)},
           {"Secret Report No. 1", new NEOTwewyItemData(31000,31000)},
           {"Secret Report No. 2", new NEOTwewyItemData(31001,31001)},
           {"Secret Report No. 3", new NEOTwewyItemData(31002,31002)},
           {"Secret Report No. 4", new NEOTwewyItemData(31003,31003)},
           {"Secret Report No. 5", new NEOTwewyItemData(31004,31004)},
           {"Secret Report No. 6", new NEOTwewyItemData(31005,31005)},
           {"Secret Report No. 7", new NEOTwewyItemData(31006,31006)},
           {"Secret Report No. 8", new NEOTwewyItemData(31007,31007)},
           {"Secret Report No. 9", new NEOTwewyItemData(31008,31008)},
           {"Secret Report No. 10", new NEOTwewyItemData(31009,31009)},
           {"Secret Report No. 11", new NEOTwewyItemData(31010,31010)},
           {"Secret Report No. 12", new NEOTwewyItemData(31011,31011)},
           {"Secret Report No. 13", new NEOTwewyItemData(31012,31012)},
           {"Secret Report No. 14", new NEOTwewyItemData(31013,31013)},
           {"Secret Report No. 15", new NEOTwewyItemData(31014,31014)},
           {"Secret Report No. 16", new NEOTwewyItemData(31015,31015)},
           {"Secret Report No. 17", new NEOTwewyItemData(31016,31016)},
           {"Secret Report No. 18", new NEOTwewyItemData(31017,31017)},
           {"Secret Report No. 19", new NEOTwewyItemData(31018,31018)},
           {"Secret Report No. 20", new NEOTwewyItemData(31019,31019)},
           {"Secret Report No. 21", new NEOTwewyItemData(31020,31020)},
           {"Secret Report No. 22", new NEOTwewyItemData(31021,31021)},
           {"Secret Report No. 23", new NEOTwewyItemData(31022,31022)},
           {"Secret Report No. 24", new NEOTwewyItemData(31023,31023)},
           {"Tips & Tricks Vol. 1", new NEOTwewyItemData(31100,31100)},
           {"Tips & Tricks Vol. 2", new NEOTwewyItemData(31101,31101)},
           {"Tips & Tricks Vol. 3", new NEOTwewyItemData(31102,31102)},
           {"Tips & Tricks Vol. 4", new NEOTwewyItemData(31103,31103)},
           {"Tips & Tricks Vol. 5", new NEOTwewyItemData(31104,31104)},
           {"Tips & Tricks Vol. 6", new NEOTwewyItemData(31105,31105)},
           {"Tips & Tricks Vol. 7", new NEOTwewyItemData(31106,31106)},
           {"Tips & Tricks Vol. 8", new NEOTwewyItemData(31107,31107)},
           {"Tips & Tricks Vol. 9", new NEOTwewyItemData(31108,31108)},
           {"Tips & Tricks Vol. 10", new NEOTwewyItemData(31109,31109)},
           {"Tips & Tricks Vol. 11", new NEOTwewyItemData(31110,31110)},
           {"Tips & Tricks Vol. 12", new NEOTwewyItemData(31111,31111)},
           {"Tips & Tricks Vol. 13", new NEOTwewyItemData(31112,31112)},
           {"Tips & Tricks Vol. 14", new NEOTwewyItemData(31113,31113)},
           {"Tips & Tricks Vol. 15", new NEOTwewyItemData(31114,31114)},
           {"Tips & Tricks Vol. 16", new NEOTwewyItemData(31115,31115)},
           {"Tips & Tricks Vol. 17", new NEOTwewyItemData(31116,31116)},
           {"Tips & Tricks Vol. 18", new NEOTwewyItemData(31117,31117)},
           {"Tips & Tricks Vol. 19", new NEOTwewyItemData(31118,31118)},
           {"Tips & Tricks Vol. 20", new NEOTwewyItemData(31119,31119)},
           {"Tips & Tricks Vol. 21", new NEOTwewyItemData(31120,31120)},
           {"Tips & Tricks Vol. 22", new NEOTwewyItemData(31121,31121)},
           {"Tips & Tricks Vol. 23", new NEOTwewyItemData(31122,31122)},
           {"Tips & Tricks Vol. 24", new NEOTwewyItemData(31123,31123)},
           {"Tips & Tricks Vol. 25", new NEOTwewyItemData(31124,31124)},
           {"Tips & Tricks Vol. 26", new NEOTwewyItemData(31125,31125)},
           {"Tips & Tricks Vol. 27", new NEOTwewyItemData(31126,31126)},
           {"Tips & Tricks Vol. 28", new NEOTwewyItemData(31127,31127)},
           {"Tips & Tricks Vol. 29", new NEOTwewyItemData(31128,31128)},
           {"Tips & Tricks Vol. 30", new NEOTwewyItemData(31129,31129)},
           {"Tips & Tricks Vol. 31", new NEOTwewyItemData(31130,31130)},
           {"Tips & Tricks Vol. 32", new NEOTwewyItemData(31131,31131)},
           {"Tips & Tricks Vol. 33", new NEOTwewyItemData(31132,31132)},
           {"Tips & Tricks Vol. 34", new NEOTwewyItemData(31133,31133)},
           {"Tips & Tricks Vol. 35", new NEOTwewyItemData(31134,31134)},
           {"Tips & Tricks Vol. 36", new NEOTwewyItemData(31135,31135)},
           {"Tips & Tricks Vol. 37", new NEOTwewyItemData(31136,31136)},
           {"Tips & Tricks Vol. 38", new NEOTwewyItemData(31137,31137)},
           {"Tips & Tricks Vol. 39", new NEOTwewyItemData(31138,31138)},
           {"Tips & Tricks Vol. 40", new NEOTwewyItemData(31139,31139)},
           {"Fighting as a Team", new NEOTwewyItemData(31200,31200)},
           {"Combos", new NEOTwewyItemData(31201,31201)},
           {"Dodging", new NEOTwewyItemData(31202,31202)},
           {"Noise Counterattacks", new NEOTwewyItemData(31203,31203)},
           {"Elemental Affinities", new NEOTwewyItemData(31204,31204)},
           {"Status Ailments", new NEOTwewyItemData(31205,31205)},
           {"Experience Points", new NEOTwewyItemData(31206,31206)},
           {"Killing It in Combat", new NEOTwewyItemData(31207,31207)},
           {"Powered-Up Mashups", new NEOTwewyItemData(31208,31208)},
           {"Killer Remixes", new NEOTwewyItemData(31209,31209)},
           {"Picking Up Pins", new NEOTwewyItemData(31211,31211)},
           {"Evolving Pins", new NEOTwewyItemData(31212,31212)},
           {"Pin Ensembles", new NEOTwewyItemData(31213,31213)},
           {"Uber Pins", new NEOTwewyItemData(31214,31214)},
           {"Collecting Pins", new NEOTwewyItemData(31215,31215)},
           {"Pin Decks", new NEOTwewyItemData(31216,31216)},
           {"Scanning", new NEOTwewyItemData(31217,31217)},
           {"Noise Symbols", new NEOTwewyItemData(31218,31218)},
           {"Chaining Battles", new NEOTwewyItemData(31219,31219)},
           {"Red Noise Symbols", new NEOTwewyItemData(31220,31220)},
           {"Blue Noise Symbols", new NEOTwewyItemData(31221,31221)},
           {"Pink Noise Symbols", new NEOTwewyItemData(31222,31222)},
           {"Fighting Pig Noise", new NEOTwewyItemData(31223,31223)},
           {"Pale Noise Symbols", new NEOTwewyItemData(31224,31224)},
           {"Orange Noise Symbols", new NEOTwewyItemData(31225,31225)},
           {"Farming FP", new NEOTwewyItemData(31226,31226)},
           {"Emotion Noise: Enraged", new NEOTwewyItemData(31227,31227)},
           {"Emotion Noise: Somber", new NEOTwewyItemData(31228,31228)},
           {"Emotion Noise: Serene", new NEOTwewyItemData(31229,31229)},
           {"Emotion Noise: Fearful", new NEOTwewyItemData(31230,31230)},
           {"ShibuPay", new NEOTwewyItemData(31231,31231)},
           {"Abilities", new NEOTwewyItemData(31232,31232)},
           {"Style", new NEOTwewyItemData(31233,31233)},
           {"Shop Quests", new NEOTwewyItemData(31234,31234)},
           {"Becoming a Regular", new NEOTwewyItemData(31235,31235)},
           {"Dining Out", new NEOTwewyItemData(31236,31236)},
           {"Favorite Foods", new NEOTwewyItemData(31237,31237)},
           {"Udagawa Graffiti Wall", new NEOTwewyItemData(31238,31238)},
           {"Scramble Slams", new NEOTwewyItemData(31239,31239)},
           {"Mental Notes", new NEOTwewyItemData(31240,31240)},
           {"Social Network Skills", new NEOTwewyItemData(31241,31241)},
           {"Side Quests", new NEOTwewyItemData(31242,31242)},
           {"Chapter Select", new NEOTwewyItemData(31243,31243)},
           {"(CD) Track 1", new NEOTwewyItemData(32000,32000)},
           {"(CD) Track 11", new NEOTwewyItemData(32001,32001)},
           {"(CD) Track 5", new NEOTwewyItemData(32002,32002)},
           {"(CD) Track 8", new NEOTwewyItemData(32003,32003)},
           {"(CD) Track 12", new NEOTwewyItemData(32004,32004)},
           {"(CD) Track 9", new NEOTwewyItemData(32005,32005)},
           {"(CD) Track 15", new NEOTwewyItemData(32006,32006)},
           {"(CD) Track 6", new NEOTwewyItemData(32007,32007)},
           {"(CD) Track 18", new NEOTwewyItemData(32008,32008)},
           {"(CD) Track 10", new NEOTwewyItemData(32009,32009)},
           {"(CD) Track 19", new NEOTwewyItemData(32010,32010)},
           {"(CD) Track 16", new NEOTwewyItemData(32011,32011)},
           {"(CD) Track 14", new NEOTwewyItemData(32012,32012)},
           {"(CD) Track 17", new NEOTwewyItemData(32013,32013)},
           {"(CD) Track 4", new NEOTwewyItemData(32014,32014)},
           {"(CD) Track 3", new NEOTwewyItemData(32015,32015)},
           {"(CD) Track 13", new NEOTwewyItemData(32016,32016)},
           {"(CD) Track 7", new NEOTwewyItemData(32017,32017)},
           {"(CD) Track 21", new NEOTwewyItemData(32018,32018)},
           {"(CD) Track 20", new NEOTwewyItemData(32019,32019)},
           {"(CD) Track 29", new NEOTwewyItemData(32020,32020)},
           {"(CD) Track 2", new NEOTwewyItemData(32021,32021)},
           {"(CD) Track 30", new NEOTwewyItemData(32022,32022)},
           {"(CD) Track 22", new NEOTwewyItemData(32023,32023)},
           {"(CD) Track 23", new NEOTwewyItemData(32024,32024)},
           {"(CD) Track 24", new NEOTwewyItemData(32025,32025)},
           {"(CD) Track 25", new NEOTwewyItemData(32026,32026)},
           {"(CD) Track 26", new NEOTwewyItemData(32027,32027)},
           {"(CD) Track 27", new NEOTwewyItemData(32028,32028)},
           {"(CD) Track 28", new NEOTwewyItemData(32029,32029)},
           {"(CD) Track 48", new NEOTwewyItemData(32030,32030)},
           {"(CD) Track 44", new NEOTwewyItemData(32031,32031)},
           {"(CD) Track 38", new NEOTwewyItemData(32032,32032)},
           {"(CD) Track 47", new NEOTwewyItemData(32033,32033)},
           {"(CD) Track 43", new NEOTwewyItemData(32034,32034)},
           {"(CD) Track 36", new NEOTwewyItemData(32035,32035)},
           {"(CD) Track 45", new NEOTwewyItemData(32036,32036)},
           {"(CD) Track 34", new NEOTwewyItemData(32037,32037)},
           {"(CD) Track 40", new NEOTwewyItemData(32038,32038)},
           {"(CD) Track 46", new NEOTwewyItemData(32039,32039)},
           {"(CD) Track 41", new NEOTwewyItemData(32040,32040)},
           {"(CD) Track 49", new NEOTwewyItemData(32041,32041)},
           {"(CD) Track 37", new NEOTwewyItemData(32042,32042)},
           {"(CD) Track 39", new NEOTwewyItemData(32043,32043)},
           {"(CD) Track 33", new NEOTwewyItemData(32044,32044)},
           {"(CD) Track 32", new NEOTwewyItemData(32045,32045)},
           {"(CD) Track 50", new NEOTwewyItemData(32046,32046)},
           {"(CD) Track 35", new NEOTwewyItemData(32047,32047)},
           {"(CD) Track 42", new NEOTwewyItemData(32048,32048)},
           {"(CD) Track 51", new NEOTwewyItemData(32049,32049)},
           {"(CD) Track 31", new NEOTwewyItemData(32050,32050)},
           {"5 FP", new NEOTwewyItemData(33001,30000,5)},
           {"3x Rare Metal", new NEOTwewyItemData(33002,5101,3)},
           {"3x Tektite", new NEOTwewyItemData(33003,5102,3)},
           {"2 FP", new NEOTwewyItemData(33004,30000,2)},
           {"3 FP", new NEOTwewyItemData(33005,30000,3)},
           {"4 FP", new NEOTwewyItemData(33006,30000,4)},
           {"2x Axion", new NEOTwewyItemData(33007,5107,2)},
           {"3x 10000 Yen", new NEOTwewyItemData(33008,5008,3)},
           {"SNS Node: Rindo Kanade", new NEOTwewyItemData(50000,0, type: ItemType.SocialNode)},
           {"SNS Node: Tosai 'Fret' Furesawa", new NEOTwewyItemData(50003,3, type: ItemType.SocialNode)},
           {"SNS Node: Nagi Usui", new NEOTwewyItemData(50004,4, type: ItemType.SocialNode)},
           {"SNS Node: Sho Minamimoto", new NEOTwewyItemData(50007,7, type: ItemType.SocialNode)},
           {"SNS Node: Tanzo Kubo", new NEOTwewyItemData(50009,9, type: ItemType.SocialNode)},
           {"SNS Node: Ayano Kamachi", new NEOTwewyItemData(50014,14, type: ItemType.SocialNode)},
           {"SNS Node: Fuya Kawahara", new NEOTwewyItemData(50015,15, type: ItemType.SocialNode)},
           {"SNS Node: Eiji Oji", new NEOTwewyItemData(50026,26, type: ItemType.SocialNode)},
           {"SNS Node: Kohei Toyohashi", new NEOTwewyItemData(50028,28, type: ItemType.SocialNode)},
           {"SNS Node: Yoko Norimoto", new NEOTwewyItemData(50029,29, type: ItemType.SocialNode)},
           {"SNS Node: Katsuhiko Tanimaru", new NEOTwewyItemData(50033,33, type: ItemType.SocialNode)},
           {"SNS Node: Reaper", new NEOTwewyItemData(50036,36, type: ItemType.SocialNode)},
           {"SNS Node: Yuika Kaga", new NEOTwewyItemData(50042,42, type: ItemType.SocialNode)},
           {"SNS Node: Yusei Iseya", new NEOTwewyItemData(50044,44, type: ItemType.SocialNode)},
           {"SNS Node: Shuntaro Harima", new NEOTwewyItemData(50045,45, type: ItemType.SocialNode)},
           {"SNS Node: Jun Sonobe", new NEOTwewyItemData(50064,64, type: ItemType.SocialNode)},
           {"SNS Node: Akari Minamino", new NEOTwewyItemData(50065,65, type: ItemType.SocialNode)},
           {"SNS Node: Sakura Koga", new NEOTwewyItemData(50066,66, type: ItemType.SocialNode)},
           {"SNS Node: Miharu Nakano", new NEOTwewyItemData(50067,67, type: ItemType.SocialNode)},
           {"SNS Node: Yudai Miki", new NEOTwewyItemData(50068,68, type: ItemType.SocialNode)},
           {"SNS Node: Kaoru Nitobe", new NEOTwewyItemData(50069,69, type: ItemType.SocialNode)},
           {"SNS Node: Michihisa Tadashima", new NEOTwewyItemData(50070,70, type: ItemType.SocialNode)},
           {"SNS Node: Jo Makita", new NEOTwewyItemData(50071,71, type: ItemType.SocialNode)},
           {"SNS Node: Rei Mogi", new NEOTwewyItemData(50072,72, type: ItemType.SocialNode)},
           {"SNS Node: Sumire Chiba", new NEOTwewyItemData(50073,73, type: ItemType.SocialNode)},
           {"SNS Node: Genzo Koitabashi", new NEOTwewyItemData(50075,75, type: ItemType.SocialNode)},
           {"SNS Node: Hirofumi Itoguchi", new NEOTwewyItemData(50076,76, type: ItemType.SocialNode)},
           {"SNS Node: Sayoko Morohoshi", new NEOTwewyItemData(50077,77, type: ItemType.SocialNode)},
           {"SNS Node: Akira Ishiwa", new NEOTwewyItemData(50078,78, type: ItemType.SocialNode)},
           {"SNS Node: Kana Inada", new NEOTwewyItemData(50079,79, type: ItemType.SocialNode)},
           {"SNS Node: Renka Sakuma", new NEOTwewyItemData(50080,80, type: ItemType.SocialNode)},
           {"SNS Node: Rina Todo", new NEOTwewyItemData(50081,81, type: ItemType.SocialNode)},
           {"SNS Node: Mai Iseya", new NEOTwewyItemData(50082,82, type: ItemType.SocialNode)},
           {"SNS Node: Miki Saionji", new NEOTwewyItemData(50083,83, type: ItemType.SocialNode)},
           {"SNS Node: Rintaro Nakagawa", new NEOTwewyItemData(50084,84, type: ItemType.SocialNode)},
           {"SNS Node: Naoto Kuwata", new NEOTwewyItemData(50085,85, type: ItemType.SocialNode)},
           {"SNS Node: Aika Kuribayashi", new NEOTwewyItemData(50086,86, type: ItemType.SocialNode)},
           {"SNS Node: Ken Doi", new NEOTwewyItemData(50087,87, type: ItemType.SocialNode)},
           {"SNS Node: Aadiv", new NEOTwewyItemData(50088,88, type: ItemType.SocialNode)},
           {"SNS Node: Suzu Ito", new NEOTwewyItemData(50089,89, type: ItemType.SocialNode)},
           {"SNS Node: Masaya", new NEOTwewyItemData(50090,90, type: ItemType.SocialNode)},
           {"SNS Node: Tsukihime", new NEOTwewyItemData(50091,91, type: ItemType.SocialNode)},
           {"SNS Node: Izumi Ariyoshi", new NEOTwewyItemData(50092,92, type: ItemType.SocialNode)},
           {"SNS Node: Shinobu Sato", new NEOTwewyItemData(50093,93, type: ItemType.SocialNode)},
           {"SNS Node: Rieko Kawahara", new NEOTwewyItemData(50094,94, type: ItemType.SocialNode)},
           {"SNS Node: Trader Ryoji", new NEOTwewyItemData(50095,95, type: ItemType.SocialNode)},
           {"EASY Difficulty", new NEOTwewyItemData(60000,0, type: ItemType.Skill)},
           {"HARD Difficulty", new NEOTwewyItemData(60001,1, type: ItemType.Skill)},
           {"ULTIMATE Difficulty", new NEOTwewyItemData(60002,2, type: ItemType.Skill)},
           {"Regroup and Retry", new NEOTwewyItemData(60003,3, type: ItemType.Skill)},
           {"Plentiful Pins", new NEOTwewyItemData(60004,4, type: ItemType.Skill, same_skill: [5])},
           {"HP Retainer", new NEOTwewyItemData(60006,6, type: ItemType.Skill, same_skill: [7])},
           {"HP Viewer", new NEOTwewyItemData(60008,8, type: ItemType.Skill)},
           {"Divine Dodge", new NEOTwewyItemData(60009,9, type: ItemType.Skill)},
           {"Formidable Footing", new NEOTwewyItemData(60010,10, type: ItemType.Skill)},
           {"Chain Extender", new NEOTwewyItemData(60011,11, type: ItemType.Skill, same_skill: [12, 13])},
           {"More Rare Noise", new NEOTwewyItemData(60014,14, type: ItemType.Skill)},
           {"Slo-Mo Rare Noise", new NEOTwewyItemData(60015,15, type: ItemType.Skill)},
           {"Noise Magnet", new NEOTwewyItemData(60016,16, type: ItemType.Skill, same_skill: [17])},
           {"Elegant Strategists", new NEOTwewyItemData(60018,18, type: ItemType.Skill)},
           {"Girl Power", new NEOTwewyItemData(60019,19, type: ItemType.Skill)},
           {"Best Buds", new NEOTwewyItemData(60020,20, type: ItemType.Skill)},
           {"Lethal Legends", new NEOTwewyItemData(60021,21, type: ItemType.Skill)},
           {"Protag Partners", new NEOTwewyItemData(60022,22, type: ItemType.Skill)},
           {"FanGO Fanatics", new NEOTwewyItemData(60023,23, type: ItemType.Skill)},
           {"Lives of the Party", new NEOTwewyItemData(60024,24, type: ItemType.Skill)},
           {"Brand Synergy", new NEOTwewyItemData(60025,25, type: ItemType.Skill)},
           {"Tasty Treats", new NEOTwewyItemData(60026,26, type: ItemType.Skill)},
           {"ShibuPay Expansion", new NEOTwewyItemData(60027,27, type: ItemType.Skill, same_skill: [28])},
           {"ShibuPay Bonus", new NEOTwewyItemData(60029,29, type: ItemType.Skill, same_skill: [30])},
           {"Evolutionary Secrets", new NEOTwewyItemData(60031,31, type: ItemType.Skill)},
           {"Pin Multi-Wield", new NEOTwewyItemData(60032,32, type: ItemType.Skill, same_skill: [98])},
           {"Uber Pin Unlock", new NEOTwewyItemData(60033,33, type: ItemType.Skill, same_skill: [34, 35, 36, 37, 38])},
           {"Dive Extension", new NEOTwewyItemData(60039,39, type: ItemType.Skill, same_skill: [40])},
           {"Bossy Noise", new NEOTwewyItemData(60041,41, type: ItemType.Skill)},
           {"Pigtionary", new NEOTwewyItemData(60042,42, type: ItemType.Skill)},
           {"Pigdar", new NEOTwewyItemData(60043,43, type: ItemType.Skill)},
           {"Super Soundsurf", new NEOTwewyItemData(60044,44, type: ItemType.Skill)},
           {"Up-and-Over", new NEOTwewyItemData(60045,45, type: ItemType.Skill)},
           {"ShibuPay Autoload", new NEOTwewyItemData(60046,46, type: ItemType.Skill)},
           {"Beatdrop Bonus", new NEOTwewyItemData(60047,47, type: ItemType.Skill)},
           {"Autostyle", new NEOTwewyItemData(60048,48, type: ItemType.Skill)},
           {"Garage Sale", new NEOTwewyItemData(60049,49, type: ItemType.Skill)},
           {"Bonus Deck", new NEOTwewyItemData(60050,50, type: ItemType.Skill, same_skill: [51])},
           {"Bon Appetit (Hachiko Cafe)", new NEOTwewyItemData(60053,53, type: ItemType.Skill)},
           {"Bon Appetit (Justice Burger)", new NEOTwewyItemData(60054,54, type: ItemType.Skill)},
           {"Bon Appetit (Donburi Town)", new NEOTwewyItemData(60057,57, type: ItemType.Skill)},
           {"Bon Appetit (Glutton 4 Gluten)", new NEOTwewyItemData(60058,58, type: ItemType.Skill)},
           {"Bon Appetit (SBY BBQ)", new NEOTwewyItemData(60059,59, type: ItemType.Skill)},
           {"Bon Appetit (Vegelovers)", new NEOTwewyItemData(60064,64, type: ItemType.Skill)},
           {"Bon Appetit (Bubblevision)", new NEOTwewyItemData(60066,66, type: ItemType.Skill)},
           {"Bon Appetit (Udagawa Parfait)", new NEOTwewyItemData(60074,74, type: ItemType.Skill)},
           {"Bon Appetit (SPICY CURRY DON)", new NEOTwewyItemData(60075,75, type: ItemType.Skill)},
           {"Bon Appetit (Crowned Curry)", new NEOTwewyItemData(60076,76, type: ItemType.Skill)},
           {"Bon Appetit (Suzu Slurpz)", new NEOTwewyItemData(60077,77, type: ItemType.Skill)},
           {"Bon Appetit (Kyoto Sweets)", new NEOTwewyItemData(60081,81, type: ItemType.Skill)},
           {"Bon Appetit (CutiePies)", new NEOTwewyItemData(60083,83, type: ItemType.Skill)},
           {"Bon Appetit (Asia Fantasia)", new NEOTwewyItemData(60088,88, type: ItemType.Skill)},
           {"Bon Appetit (Moyai Mart)", new NEOTwewyItemData(60091,91, type: ItemType.Skill)},
           {"Bon Appetit (somedrinks)", new NEOTwewyItemData(60095,95, type: ItemType.Skill)},
           {"Bon Appetit (Tacos y Mas Tacos)", new NEOTwewyItemData(60096,96, type: ItemType.Skill)},
           {"Bon Appetit (fluffy 'n' sweet)", new NEOTwewyItemData(60097,97, type: ItemType.Skill)},
           {"[High quality]", new NEOTwewyItemData(710010,10010, type: ItemType.Keyword)},
           {"[Peace of mind]", new NEOTwewyItemData(710020,10020, type: ItemType.Keyword)},
           {"[Best friend]", new NEOTwewyItemData(710030,10030, type: ItemType.Keyword)},
           {"[Low price]", new NEOTwewyItemData(710040,10040, type: ItemType.Keyword)},
           {"[Soul]", new NEOTwewyItemData(710050,10050, type: ItemType.Keyword)},
           {"[Rival]", new NEOTwewyItemData(710060,10060, type: ItemType.Keyword)},
           {"[TOWER RECORDS]", new NEOTwewyItemData(710070,10070, type: ItemType.Keyword)},
           {"[Internet]", new NEOTwewyItemData(710080,10080, type: ItemType.Keyword)},
           {"[Attitude]", new NEOTwewyItemData(710090,10090, type: ItemType.Keyword)},
           {"[Time]", new NEOTwewyItemData(710100,10100, type: ItemType.Keyword)},
           {"[Spain Hill]", new NEOTwewyItemData(710110,10110, type: ItemType.Keyword)},
           {"[Shibuya River]", new NEOTwewyItemData(710120,10120, type: ItemType.Keyword)},
           {"[Favorite]", new NEOTwewyItemData(710130,10130, type: ItemType.Keyword)},
           {"[World]", new NEOTwewyItemData(710140,10140, type: ItemType.Keyword)},
           {"[New characters]", new NEOTwewyItemData(710150,10150, type: ItemType.Keyword)},
           {"[Bubble tea cafe]", new NEOTwewyItemData(710160,10160, type: ItemType.Keyword)},
           {"[Curry]", new NEOTwewyItemData(710170,10170, type: ItemType.Keyword)},
           {"[Complex]", new NEOTwewyItemData(710180,10180, type: ItemType.Keyword)},
           {"[Protect]", new NEOTwewyItemData(720010,20010, type: ItemType.Keyword)},
           {"[Meet]", new NEOTwewyItemData(720020,20020, type: ItemType.Keyword)},
           {"[Cry]", new NEOTwewyItemData(720030,20030, type: ItemType.Keyword)},
           {"[Search]", new NEOTwewyItemData(720040,20040, type: ItemType.Keyword)},
           {"[Buy]", new NEOTwewyItemData(720050,20050, type: ItemType.Keyword)},
           {"[Go up]", new NEOTwewyItemData(720060,20060, type: ItemType.Keyword)},
           {"[Tell fortune]", new NEOTwewyItemData(720070,20070, type: ItemType.Keyword)},
           {"[Cherish]", new NEOTwewyItemData(720080,20080, type: ItemType.Keyword)},
           {"[Abandon]", new NEOTwewyItemData(720090,20090, type: ItemType.Keyword)},
           {"[Go]", new NEOTwewyItemData(720100,20100, type: ItemType.Keyword)},
           {"[Important]", new NEOTwewyItemData(730010,30010, type: ItemType.Keyword)},
           {"[Appropriate]", new NEOTwewyItemData(730020,30020, type: ItemType.Keyword)},
           {"[Bad]", new NEOTwewyItemData(730030,30030, type: ItemType.Keyword)},
           {"[Numerous]", new NEOTwewyItemData(730040,30040, type: ItemType.Keyword)},
           {"Fret", new NEOTwewyItemData(400003,3, type: ItemType.PlayerCharacter)},
           {"Nagi", new NEOTwewyItemData(400004,4, type: ItemType.PlayerCharacter)},
           {"Minamimoto", new NEOTwewyItemData(400007,7, type: ItemType.PlayerCharacter)},
           {"Progressive VIP Unbranded", new NEOTwewyItemData(300000,0, type: ItemType.VIP)},
           {"Progressive VIP Joli becot", new NEOTwewyItemData(300002,2, type: ItemType.VIP)},
           {"Progressive VIP Top o' Topo", new NEOTwewyItemData(300001,1, type: ItemType.VIP)},
           {"Progressive VIP Gatto Nero", new NEOTwewyItemData(300013,13, type: ItemType.VIP)},
           {"Progressive VIP Shepherd House", new NEOTwewyItemData(300008,8, type: ItemType.VIP)},
           {"Progressive VIP HOG FANG", new NEOTwewyItemData(300012,12, type: ItemType.VIP)},
           {"Progressive VIP MONOCROW", new NEOTwewyItemData(300010,10, type: ItemType.VIP)},
           {"Progressive VIP garagara", new NEOTwewyItemData(300006,6, type: ItemType.VIP)},
           {"Progressive VIP NATURAL PUPPY", new NEOTwewyItemData(300011,11, type: ItemType.VIP)},
           {"Progressive VIP ConyxCony", new NEOTwewyItemData(300004,4, type: ItemType.VIP)},
           {"Progressive VIP Tigre PUNKS", new NEOTwewyItemData(300003,3, type: ItemType.VIP)},
           {"Progressive VIP RyuGu", new NEOTwewyItemData(300005,5, type: ItemType.VIP)},


       };
//End of generated item dictionary

        private static Dictionary<ItemType, Dictionary<int, List<string>>> ID_TO_NAMES = item_data.GroupBy(x => x.Value.type).ToDictionary(group => group.Key, group => group.GroupBy(x => x.Value.id).ToDictionary(x => x.Key, x => x.Select(x => x.Key).ToList()));

        public static bool TryGetName(int game_id, ItemType type, out string name)
        {
            if(ID_TO_NAMES[type].TryGetValue(game_id, out List<string> names))
            {
                name = names[0];
                return true;
            }
            name = "";
            return false;
        }


        public static Dictionary<int, int> EXPECTED_LEVEL_PER_REGION = new(){
            { 0, 1 },
            { 1, 2 },
            {2, 4 },
            {3, 7 },
            {4, 9 },
            {5, 14 },
            {6, 20 },
            {7, 25 },
            {8, 26 },
            {9, 27 },
            {10, 29 },
            {11, 32 },
            {12, 34 },
            {13, 35 },
            {14, 36 },
            {15, 37 },
            {16, 38 },
            {17, 40 },
            {18, 45 },
            {19, 47 },
            {20, 50 },
            {21, 53 },
            {22, 53 },
            {23, 53 },
            {24, 80 },
        };

        //-------------------------------------------------JSON DATA
        private static string SHOP_NODE_PATH = "Mods/NeoTwewyArchipelago/Data/shop_social_nodes.json";
        private static string ITEM_GROUP_PATH = "Mods/NeoTwewyArchipelago/Data/ItemGroups.json";
        private static string ENTRANCE_PATH = "Mods/NeoTwewyArchipelago/Data/day_entrances.json";
        private static string IMPRINT_RULE_PATH = "Mods/NeoTwewyArchipelago/Data/imprint_rules.json";

        public static Dictionary<int, List<int>> SHOP_TO_NODES = new() { };
        public static Dictionary<string, List<string>> ITEM_GROUPS = new() { };
        public static Dictionary<string, Entrance> ENTRANCES = new Dictionary<string, Entrance>();
        public static Dictionary<string, Rule> IMPRINT_RULES = new Dictionary<string, Rule>();

        //private static Dictionary<string, Dictionary> PATH_MAPPING = new Dictionary<string, Dictionary>();

        public static void Initialize() //TODO WE Need a better method for this!!!!
        {
            if (File.Exists(SHOP_NODE_PATH))
            {
                string json = File.ReadAllText(SHOP_NODE_PATH);
                try
                {
                    SHOP_TO_NODES = JsonConvert.DeserializeObject<Dictionary<int, List<int>>>(json);
                }
                catch (Exception e)
                {
                    MelonLogger.Error(e);
                    MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Red, $"File missing at {SHOP_NODE_PATH}, please make sure you installed the mod correctly!");
                    return;
                } 
            } else
            {
                MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Red, $"File missing at {SHOP_NODE_PATH}, please make sure you installed the mod correctly!");
            }
            //ITEM_GROUPS
            if (File.Exists(ITEM_GROUP_PATH))
            {
                string json = File.ReadAllText(ITEM_GROUP_PATH);
                try
                {
                    ITEM_GROUPS = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(json);
                }
                catch (Exception e)
                {
                    MelonLogger.Error(e);
                    MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Red, $"File missing at {ITEM_GROUP_PATH}, please make sure you installed the mod correctly!");
                    return;
                }
            }
            else
            {
                MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Red, $"File missing at {ITEM_GROUP_PATH}, please make sure you installed the mod correctly!");
            }
            //ENTRANCE_RULES
            if (File.Exists(ENTRANCE_PATH))
            {
                string json = File.ReadAllText(ENTRANCE_PATH);
                try
                {
                    List<JObject> object_list = JsonConvert.DeserializeObject<List<JObject>>(json);

                    foreach (JObject entry in object_list)
                    {
                        //MelonLogger.Msg(entry);
                        string from_region = entry["from_region"].ToString();
                        string to_region = entry["to_region"].ToString();

                        JObject rule_json = entry["rule"] as JObject;
                        Rule rule = new True_();
                        
                        if (rule_json != null)
                        {
                            rule = CreateRule(rule_json);
                        }

                        string condition = entry["condition"].ToString();

                        //MelonLogger.Msg($"{from_region} -> {to_region} | {rule} | {condition}");

                        Entrance entrance = new Entrance(from_region, to_region, rule, condition);

                        ENTRANCES[entrance.name] = entrance;
                    }
                }
                catch (Exception e)
                {
                    MelonLogger.Error(e);
                    MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Red, $"File missing at {ENTRANCE_PATH}, please make sure you installed the mod correctly!");
                    return;
                }
            }
            else
            {
                MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Red, $"File missing at {ENTRANCE_PATH}, please make sure you installed the mod correctly!");
            }
            //IMPRINT_RULES
            if (File.Exists(IMPRINT_RULE_PATH))
            {
                string json = File.ReadAllText(IMPRINT_RULE_PATH);
                try
                {
                    Dictionary<string,JObject> object_list = JsonConvert.DeserializeObject<Dictionary<string,JObject>>(json);

                    foreach (var pair in object_list)
                    {
                        Rule rule = CreateRule(pair.Value);
                        
                        IMPRINT_RULES[pair.Key] = rule;
                        //MelonLogger.Msg($"{pair.Key} > {IMPRINT_RULES[pair.Key]}");
                    }
                    
                }
                catch (Exception e)
                {
                    MelonLogger.Error(e);
                    MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Red, $"File missing at {IMPRINT_RULE_PATH}, please make sure you installed the mod correctly!");
                    return;
                }
            }
            else
            {
                MelonLogger.MsgDirect(MelonLoader.Logging.ColorARGB.Red, $"File missing at {IMPRINT_RULE_PATH}, please make sure you installed the mod correctly!");
            }
        }


        


        private static Rule CreateRule(JToken token)
        {
            
            string ruleName = token["type"].ToString();

            switch (ruleName)
            {
                case "Or":
                    return new Or(token["children"]!.Select(CreateRule).ToArray());

                case "And":
                    return new And(token["children"].Select(CreateRule).ToArray());

                case "HasAll":
                    string[] itemNames = token["item_names"].ToObject<string[]>();
                    return new HasAll(itemNames);

                case "Has":
                    return new Has(Convert.ToString(token["item_name"]), Convert.ToInt32(token["count"]));

                case "HasGroup":
                    return new HasGroup(Convert.ToString(token["item_name_group"]), Convert.ToInt32(token["count"]));

                case "AllSlotsBrand":
                    return new AllSlotsBrand(Convert.ToString(token["brand"]));

                case "HasEvent":
                    return new True_();

                default:
                    MelonLogger.Error($"No implementation for rule {ruleName}");
                    return new True_();
            }
        }

    }

    public class NEOTwewyItemData(int archi_id, int game_id, int count = 1, int drop_rate = 0, ItemType type = ItemType.AllItems, int[] same_skill = null)
    {
        /// <summary>
        /// Game item id
        /// </summary>
        public int id = game_id;
        public int arch_id = archi_id;
        public int count = count;
        public int reward_ID = 0;
        public int drop_rate = drop_rate;
        public ItemType type = type;
        public int[] sameSkill = same_skill ?? [];
    }

    public class Entrance(string from, string to, Rule rule, string condition = "True")
    {
        public string from_region = from;
        public string to_region = to;
        public string name = $"{from} to {to}";

        public Rule rule = rule;
        public string condition = condition;

        public bool Resolve()
        {
            //MelonLogger.Msg(condition);
            if (condition == "True")
            {
                return true;
            }
            else if (typeof(ModOptions).GetField(condition).GetValue(null) != null)
            {
                return true;
            }
            return false;
        }
    }

}
