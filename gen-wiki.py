#!/usr/bin/python

import os, re, sys
from functools import cmp_to_key

SOURCE_DIR = os.path.join(os.getcwd(),"src")
ITEM_SPRITE_DIR = os.path.join(os.getcwd(),"RawResources","ItemSprites/")
GUN_SPRITE_DIR = os.path.join(os.getcwd(),"RawResources","Ammonomicon Encounter Icon Collection/")

WIKI_PARAMS = {
  "summary" :
'''
GungeonCraft is a content mod for Enter the Gungeon, focused primarily on weapons, items, and NPCs that introduce novel and engaging mechanics.

You can download the mod or read more about it [https://thunderstore.io/c/enter-the-gungeon/p/CaptainPretzel/GungeonCraft/ on Thunderstore], view the source for the mod [https://github.com/pcrain/GungeonCraft on GitHub], and report issues with the mod [https://github.com/pcrain/GungeonCraft/issues on the GitHub issue tracker] or by pinging Captain Pretzel in the [https://discord.gg/uT7AwbcpyC Mod the Gungeon Discord].

<b>NOTE: the contents of this page are generated automatically using a script.</b> Manual edits might be overwritten (sorry)! Please contact Captain Pretzel in the Mod the Gungeon Discord if anything looks amiss!
''',

  "iconwidth" : "88px",

  "tablestyle" : '''class="wikitable sortable mw-collapsible" style="text-align:center; width: 100%;"''',

  "gauntletsummary" :
'''
The Gauntlet is an optional reward floor, accessed by leaving a Master Round on a reward pedestal after defeating a floor boss, then destroying the spiked pedestal holding it on the next floor.

The Gauntlet's main hub has seven interactable pedestals, each leading to a different path consisting of 5 combat rooms with a shared gimmick. At the end of each path, the player is rewarded with 4 hearts (or 4 armor for zero-health characters), 2 full ammo boxes, 1 spread ammo box, and the choice of one of N items (where <code>N = 1 + <number of paths cleared></code>).

Upon clearing each path, the player is teleported back to the main hub, where they may choose to either 1) complete another path for additional rewards, or 2) take a weapon corresponding to any path they've completed and leave the Gauntlet.
'''
}

VANILLA_ITEMS = {
  # "hyper_light_blaster"    : ("Hyper Light Blaster", "Hyper_Light_Blaster.png"),
  # "sunlight_javelin"       : ("Sunlight Javelin", "Sunlight_Javelin.png"),
  # "laser_lotus"            : ("Laser Lotus", "Laser_Lotus.png"),
  # "bubble_blaster"         : ("Bubble Blaster", "Bubble_Blaster.png"),
  # "gun_soul"               : ("Gun Soul", "Gun_Soul.png"),
  # "decoy"                  : ("Decoy", "Decoy.png"),
  # "explosive_decoy"        : ("Explosive Decoy", "Explosive_Decoy.png"),
  # "nanomachines"           : ("Nanomachines", "Nanomachines.png"),
  # "heroine"                : ("Heroine", "Heroine.png"),
  # "master_of_unlocking"    : ("Master of Unlocking", "Master_of_Unlocking.png"),
  # "metronome"              : ("Metronome", "Metronome.png"),
  # "backpack"               : ("Backpack", "Backpack.png"),
  # "laser_sight"            : ("Laser Sight", "Laser_Sight.png"),
  # "amulet_of_the_pit_lord" : ("Amulet of the Pit Lord", "Amulet_of_the_Pit_Lord.png"),
  # "singularity"            : ("Singularity", "Singularity.png"),
  # "stuffed_star"           : ("Stuffed Star", "Stuffed_Star.png"),
  # "shotgun_coffee"         : ("Shotgun Coffee", "Shotgun_Coffee.png"),
  # "loot_bag"               : ("Loot Bag", "Loot_Bag.png"),
  # "grappling_hook"         : ("Grappling Hook", "Grappling_Hook.png"),
  # "disarming_personality"  : ("Disarming Personality", "Disarming_Personality.png"),
  # "portable_table_device"  : ("Portable Table Device", "Portable_Table_Device.png"),
}

def applyGunDataOverrides(gunData):
  gunData["Bouncer"]["speed"]            = "Varies"
  gunData["Carpet Bomber"]["speed"]      = "Varies"
  gunData["Aimu Hakurei"]["spread"]      = "Varies"
  gunData["Aimu Hakurei"]["firerate"]    = "Varies"
  gunData["Aimu Hakurei"]["ammo"]        = "{{infinity}}"
  gunData["Quarter Pounder"]["ammo"]     = "# of casings"
  gunData["Subtractor Beam"]["damage"]   = "Varies"
  gunData["Pistol Whip"]["damage"]       = "30 (Whip), 15 (Proj.)"
  gunData["Pistol Whip"]["firerate"]     = "0.42" # 0.40 + 1/60, rounded
  gunData["Vacuum Cleaner"]["damage"]    = "N/A"
  gunData["Vacuum Cleaner"]["speed"]     = "N/A"
  gunData["Vacuum Cleaner"]["range"]     = "N/A"
  gunData["Vacuum Cleaner"]["knockback"] = "N/A"
  gunData["Pincushion"]["firerate"]      = "0.02" # 1/60, rounded
  gunData["Pincushion"]["damage"]        = "0.35" # as set by _NEEDLE_DAMAGE

def applySynergyDataOverrides(synergyData):
  synergyData["Fright Train"]["filename2"] = "[[File:JK-47.png]]"

def main():
  passiveData, passiveDataByClass = scanPassives()
  # passiveData = sortItems(passiveData)
  WIKI_PARAMS["passives"] = "".join([PASSIVE_TEMPLATE.format(**v) for k,v in passiveData.items()])

  activeData, activeDataByClass = scanActives()
  # activeData = sortItems(activeData)
  WIKI_PARAMS["actives"] = "".join([ACTIVE_TEMPLATE.format(**v) for k,v in activeData.items()])

  masteryData = scanMasteries()

  gunData, gunDataByClass = scanGuns(masteryData)
  applyGunDataOverrides(gunData)
  # gunData = sortItems(gunData)
  WIKI_PARAMS["guns"] = "".join([GUN_TEMPLATE.format(**v) for k,v in gunData.items()])

  synergyData = scanSynergies(passiveDataByClass, activeDataByClass, gunDataByClass)
  applySynergyDataOverrides(synergyData)
  WIKI_PARAMS["synergies"] = processSynergies(synergyData)

  npcData = getNPCs()
  WIKI_PARAMS["npcs"] = "".join([NPC_TEMPLATE.format(**v) for k,v in npcData.items()])

  enemyData = getEnemies()
  WIKI_PARAMS["enemies"] = "".join([ENEMY_TEMPLATE.format(**v) for k,v in enemyData.items()])

  characterData = getCharacters()
  WIKI_PARAMS["characters"] = "".join([CHARACTER_TEMPLATE.format(**v) for k,v in characterData.items()])

  gauntletPathData = getGauntletPaths()
  WIKI_PARAMS["gauntletpaths"] = "".join([GAUNTLET_PATH_TEMPLATE.format(**v) for k,v in gauntletPathData.items()])

  wikitext = WIKI_TEMPLATE.format(**WIKI_PARAMS)
  print(wikitext)

def sortItems(itemData):
  return dict(sorted(itemData.items(), key=cmp_to_key(item_cmp)))

def item_cmp(item1, item2):
    # item1 and item2 are (key, value) tuples
    k1, v1 = item1
    k2, v2 = item2

    # sort special / excluded / common items after normal items
    q1 = v1["quality"]
    q2 = v2["quality"]
    n1 = q1 in ["SPECIAL", "EXCLUDED", "COMMON", "???"]
    n2 = q2 in ["SPECIAL", "EXCLUDED", "COMMON", "???"]
    if n1 != n2:
      return 1 if n1 else -1
    if n1 and n2 and (q1 < q2):
      return -1
    return k1 < k2

def getGauntletPaths():
  return {
    "Acuity"    : {"filename" : imageFor(iconForGun("Acuity", nameOnly=True)),    "gunname" : "Acuity",    "description" : "Enemy bullets become invisible shortly after being fired."},
    "Alacrity"  : {"filename" : imageFor(iconForGun("Alacrity", nameOnly=True)),  "gunname" : "Alacrity",  "description" : "Enemy's move and attack at twice their normal speed, and blink to a random spot when at half health."},
    "Dexterity" : {"filename" : imageFor(iconForGun("Dexterity", nameOnly=True)), "gunname" : "Dexterity", "description" : "An intangible shadow of the player mimics the player's movements with a two second delay while shooting bullets at them."},
    "Duplicity" : {"filename" : imageFor(iconForGun("Duplicity", nameOnly=True)), "gunname" : "Duplicity", "description" : "Enemies spawn two identical, intangible copies of themselves that persist until the real enemy is defeated."},
    "Ferocity"  : {"filename" : imageFor(iconForGun("Ferocity", nameOnly=True)),  "gunname" : "Ferocity",  "description" : "Enemies have 4x their normal health and full immunity to statuses, stun, and knockback."},
    "Temerity"  : {"filename" : imageFor(iconForGun("Temerity", nameOnly=True)),  "gunname" : "Temerity",  "description" : "Enemies fire special bullets that cannot be dodged or destroyed by blanks."},
    "Tenacity"  : {"filename" : imageFor(iconForGun("Tenacity", nameOnly=True)),  "gunname" : "Tenacity",  "description" : "Player projectiles that collide with walls without hitting any enemies spawn projectiles that attack the player."},
  }

def processSynergies(synergyData):
  entries = []
  for k, v in synergyData.items():
    if len(v["itemX"]) == 0:
      entries.append(SYNERGY_TEMPLATE.format(**v))
    elif len(v["itemX"]) == 1:
      v["item3"] = v["itemX"][0]
      v["filename3"] = v["filenameX"][0]
      entries.append(SYNERGY_OPT_TEMPLATE.format(**v))
  return "".join(entries)

def getSourceFiles(sourcedir):
  for f in sorted(os.listdir(sourcedir)):
    if f.startswith("_"):
      continue
    path = os.path.join(sourcedir, f)
    if not os.path.isfile(path):
      continue
    yield path

def readAllLines(path):
  with open(path, 'r') as fin:
    return fin.read()

def findPattern(text, patt, default = "???", resolveVars = False):
  m = re.search(patt, text)
  if m is None:
    return default
  res = m.groups()[0]
  if not resolveVars:
    return res
  return resolveVariable(res, text)

def cleanItemName(item):
  return item.replace(" ","_").replace(".","").replace("'","").replace(":","").replace("-","").lower()

def imageFor(filepath):
  return f"""[[File:{filepath}]]"""

def iconForItem(item, nameOnly = False):
  name = f"""{cleanItemName(item)}_icon.png"""
  if nameOnly:
    return name
  return os.path.join(ITEM_SPRITE_DIR, name)

def iconForGun(gun, nameOnly = False):
  name = f"""{cleanItemName(gun)}_ammonomicon.png"""
  if nameOnly:
    return name
  return os.path.join(GUN_SPRITE_DIR, name)

def computeUses(text):
  if findPattern(text, r"""item\.consumable\s*=\s*(.*);""") == "false":
    return "{{infinity}}"
  uses = findPattern(text, r"""item\.numberOfUses\s*=\s*(.*);""", default=None)
  if uses is None:
    return 1
  return int(uses)

def resolveVariable(var, text):
  if re.match(r"""[0-9\.]+f""", var):
    var = var[:-1] # remove trailing f from floats

  try: return int(var)
  except: pass

  try: return float(var)
  except: pass

  varbase = var.split(".")[-1]
  res = findPattern(text, rf"""{varbase}\s*=\s*([0-9\.]+)""", default=None)
  if res is not None:
    return resolveVariable(res, text)

  # print(f" could not resolve {var}")
  return "???"

def computeItemCooldown(text):
  timed = findPattern(text, r"""ItemBuilder\.CooldownType\.Timed\s*,\s*(.+)\)""", default=None)
  if timed is not None:
    timed = resolveVariable(timed, text)
    return f"""{timed} Second{("" if (float(timed) == 1) else "s")}"""

  damage = findPattern(text, r"""ItemBuilder\.CooldownType\.Damage\s*,\s*(.+)\)""", default=None)
  if damage is not None:
    damage = resolveVariable(damage, text)
    return f"""{damage} Damage"""

  room = findPattern(text, r"""ItemBuilder\.CooldownType\.PerRoom\s*,\s*(.+)\)""", default=None)
  if room is not None:
    room = resolveVariable(room, text)
    return f"""{room} Room{("" if (float(room) == 1) else "s")}"""

  return "Instant"

def computeClipSize(text):
  size = findPattern(text, r"""\bclipSize\s*:\s*(.*?)[\s,\)]""")
  size = resolveVariable(size, text)
  if size == -1:
    return "{{infinity}}"
  return size

def computeAmmo(text):
  infAmmo = findPattern(text, r"""\binfiniteAmmo\s*:\s*(.*?)(?:\.0)?f?[,\)]""") # range of pea shooter, the default gun
  if infAmmo == "true":
    return "{{infinity}}"
  ammo = findPattern(text, r"""ammo\s*:\s*(.*?)[,\)]""", resolveVars = True)
  return ammo

def computeRange(text):
  gunRange = findPattern(text, r"""\brange\s*:\s*(.*?)(?:\.0)?f?[,\)]""", default="20") # range of pea shooter, the default gun
  gunRange = resolveVariable(gunRange, text)
  if (gunRange > 1000):
    return "{{infinity}}"
  return gunRange

def computeReloadTime(text):
  reloadTime = findPattern(text, r"""\breloadTime\s*:\s*(.*?)(?:\.0)?f?[,\)]""", default="1.5", resolveVars = True) # reload time of pea shooter, the default gun
  if (reloadTime == 0.0):
    return "Instant"
  return reloadTime

def makePrettyDescription(text):
  return text.replace("\\n\\n","<br/>").replace("\\n","<br/>")

def scanPassives():
  data = {}
  classdata = {}
  for f in getSourceFiles(os.path.join(SOURCE_DIR,"Cwaff-Passives")):
    text = readAllLines(f)
    itemname = findPattern(text, r"""ItemName\s*=\s*\"(.*)\";""")
    classname = findPattern(text, r"""public class (.*) : Cwaff""")
    entry = {
      "classname"   : classname,
      "filename"    : imageFor(iconForItem(itemname, nameOnly = True)),
      "size"        : "42",
      "itemname"    : itemname,
      "quality"     : findPattern(text, r"""item\.quality\s*=\s*ItemQuality\.(.);"""),
      "description" : makePrettyDescription(findPattern(text, r"""LongDescription\s*=\s*\"(.*)\";""")),
      }
    data[itemname] = entry
    classdata[classname] = entry
  return data, classdata

def scanActives():
  data = {}
  classdata = {}
  for f in getSourceFiles(os.path.join(SOURCE_DIR,"Cwaff-Actives")):
    text = readAllLines(f)
    itemname = findPattern(text, r"""ItemName\s*=\s*\"(.*)\";""")
    classname = findPattern(text, r"""public class (.*) : Cwaff""")
    entry = {
      "classname"   : classname,
      "size"        : "42",
      "filename"    : imageFor(iconForItem(itemname, nameOnly = True)),
      "itemname"    : itemname,
      "quality"     : findPattern(text, r"""item\.quality\s*=\s*ItemQuality\.(.);"""),
      "description" : makePrettyDescription(findPattern(text, r"""LongDescription\s*=\s*\"(.*)\";""")),
      "cooldown"    : computeItemCooldown(text),
      "numuses"     : computeUses(text),
      }
    data[itemname] = entry
    classdata[classname] = entry
  return data, classdata

def scanMasteries():
  data = {}
  masteryFile = os.path.join(SOURCE_DIR, "Cwaff-Misc", "CwaffSynergies.cs")
  lines = readAllLines(masteryFile).split("\n")
  mrx = re.compile(r"""^\s*NewMastery.*,\s*([A-Za-z0-9]+)\.ItemName""")
  for i, line in enumerate(lines):
    if not (r := mrx.match(line)):
      continue
    gun = r.groups()[0]
    desc = re.sub(r"""^\s*tip:\s*\"([^\"]+)\".*""",r"\1", lines[i+1])
    data[gun] = desc
  return data

def scanSynergies(passives, actives, guns):
  data = {}
  synergyFile = os.path.join(SOURCE_DIR, "Cwaff-Misc", "CwaffSynergies.cs")
  lines = readAllLines(synergyFile).split("\n")
  srx = re.compile(r"""^\s*NewSynergy.*?,\s*\"([^\"]+)\",\s*new\[\]\{([^\}]+)\}(, optional: new\[\]\{([^\}]+)\})?""")
  for i, line in enumerate(lines):
    if not (r := srx.match(line)):
      continue
    synergyname = r.groups()[0]
    mandatories = [s.strip() for s in r.groups()[1].split(",")]
    optionals   = []
    if (optString := r.groups()[3]) is not None:
      optionals   = [s.strip() for s in optString.split(",")]
    filenames = []
    itemnames = []
    for m in mandatories + optionals:
      if m.startswith("IName"): # one of our items
        itemname = m.split("(")[1].split(".")[0]
        if (e := passives.get(itemname, None)) is not None:
          filenames.append(e["filename"])
          itemnames.append(e["itemname"])
          continue
        if (e := actives.get(itemname, None)) is not None:
          filenames.append(e["filename"])
          itemnames.append(e["itemname"])
          continue
        if (e := guns.get(itemname, None)) is not None:
          filenames.append(e["filename"])
          itemnames.append(e["itemname"])
          continue
        continue
      item_id = m.replace('"',"")
      if (e := VANILLA_ITEMS.get(item_id, None)) is not None:
          filenames.append(f"""[[File:{e[1]}]]""")
          itemnames.append(e[0])
      else:
          cap_item = " ".join([(w if w in ["of", "the", "3rd"] else w[0].upper()+w[1:]) for w in item_id.replace("_"," ").split()])
          if cap_item == "Seven Leaf Clover":
            cap_item = "Seven-Leaf Clover"
          filenames.append(f"""[[File:{cap_item.replace(" ","_")}.png]]""")
          itemnames.append(cap_item)
    if len(filenames) < 2:
      continue
    desc = re.sub(r"""^\s*tip:\s*\"([^\"]+)\".*""",r"\1", lines[i+1])
    # data[gun] = desc
    entry = {
      "synergyname" : synergyname,
      "filename1"   : filenames[0],
      "item1"       : itemnames[0],
      "filename2"   : filenames[1],
      "item2"       : itemnames[1],
      "filenameX"   : filenames[2:],
      "itemX"       : itemnames[2:],
      "description" : desc,
      }
    data[synergyname] = entry

  # Sort synergies by name before returning
  return { k : data[k] for k in sorted(data.keys())}

def scanGuns(masteryData):
  # clipSize: -1
  data = {}
  classdata = {}
  for f in getSourceFiles(os.path.join(SOURCE_DIR,"Cwaff-Guns")):
    text = readAllLines(f)
    itemname = findPattern(text, r"""ItemName\s*=\s*\"(.*)\";""")
    classname = findPattern(text, r"""public class (.*) : (Cwaff|Gauntlet)""")
    if classname == "Exceptional":
      continue
    entry = {
      "classname"   : classname,
      "filename"    : imageFor(iconForGun(itemname, nameOnly = True)),
      "size"        : "42",
      "itemname"    : itemname,
      "quality"     : findPattern(text, r"""quality\s*:\s*ItemQuality\.([^,\)]+)"""),
      "type"        : findPattern(text, r"""shootStyle\s*:\s*ShootStyle\.([A-Za-z_]+)""").replace("SemiAutomatic", "Semi-Automatic"),
      "class"       : findPattern(text, r"""GunClass\.([A-Z_]+)[,\)]"""),
      "magazine"    : computeClipSize(text),
      "ammo"        : computeAmmo(text),
      "damage"      : findPattern(text, r"""damage\s*:\s*(.*?)(?:\.0)?f?[,\)]""", default="4", resolveVars = True), # damage of pea shooter, the default gun
      "speed"       : findPattern(text, r"""speed\s*:\s*(.*?)(?:\.0)?f?[,\)]""", default="20"), # velocity of pea shooter, the default gun
      "range"       : computeRange(text),
      "knockback"   : findPattern(text, r"""force\s*:\s*([0-9\.]+?)(?:\.0)?f?[,\)]""", default="20", resolveVars = True), # force of pea shooter, the default gun
      "firerate"    : findPattern(text, r"""cooldown\s*:\s*(.*?)(?:\.0)?f?[,\)]""", default="0.15", resolveVars = True), # cooldown of pea shooter, the default gun
      "reloadspeed" : computeReloadTime(text),
      "spread"      : findPattern(text, r"""angleVariance\s*:\s*(.*?)(?:\.0)?f?[,\)]""", default="10"), # spread of pea shooter, the default gun
      "shortdesc"   : findPattern(text, r"""ShortDescription\s*=\s*\"(.*)\";"""),
      "description" : makePrettyDescription(findPattern(text, r"""LongDescription\s*=\s*\"(.*)\";""")),
      "mastery"     : "",
      }
    masteryDesc = masteryData.get(entry["classname"], None)
    if masteryDesc is not None:
      entry["mastery"] = f"{MASTERY_TEMPLATE}{masteryDesc}"
    if entry["speed"] == "-1":
      entry["speed"] = "{{infinity}}"
    data[itemname] = entry
    classdata[classname] = entry
  return data, classdata

def getNPCs():
  return {
    "cammy" : {
      "filename"    : imageFor("cammy_idle_001.png"),
      "npcname"     : "Cammy",
      "icon"        : imageFor("cammy_icon.png"),
      "type"        : "Shopkeeper",
      "description" : "Sells 3 random unlocked companions at a 30% discount. Cannot be stolen from.",
    },
    "bart" : {
      "filename"    : imageFor("bart_idle_001.png"),
      "npcname"     : "Bart",
      "icon"        : imageFor("bart_icon.png"),
      "type"        : "Shopkeeper",
      "description" : "Barters 3 random D-A quality items for any higher-tiered item. Bartering is done by dropping a single item on the floor within the shop room and attempting to purchase an item. Bartered items are destroyed upon a successful trade.",
    },
    "kevlar" : {
      "filename"    : imageFor("kevlar_idle_001.png"),
      "npcname"     : "Kevlar",
      "icon"        : imageFor("kevlar_icon.png"),
      "type"        : "Shopkeeper",
      "description" : "Sells Insurance Policies for 30 casings each. Insurance Policies can be used on any grounded item or gun to insure it, making the item spawn in a special chest at the beginning of your next run.",
    },
    "don" : {
      "filename"    : imageFor("don_idle_001.png"),
      "npcname"     : "Don",
      "icon"        : imageFor("don_icon.png"),
      "type"        : "Pizza Kitchen Owner",
      "description" : "Hires part time employees to deliver pizza to hungry Bullet Kin.",
    },
    "skeleton" : {
      "filename"    : "",
      "npcname"     : "???",
      "icon"        : "",
      "type"        : "Friend? Enemy?",
      "description" : "A mysterious figure from a different time and place that somehow ended up in the Gungeon.",
    },
  }

def getEnemies():
  return {
    "shmuppy" : {
      "filename"      : imageFor("shmuppy_idle_front_right_001.png"),
      "enemyname"     : "[https://www.deviantart.com/titaniumgrunt7/art/Enter-the-Gungeon-Shmuppy-715527348 Shmuppy]",
      "type"          : "Normal Enemy",
      "notes"         : "Occasionally spawns alongside Bullet Kin. Will attempt to distract the player and deflect bullets with its bark.",
    },
  }

def getCharacters():
  return {
    "rogo" : {
      "filename"      : imageFor("rogo_happy.png"),
      "charname"      : "Rogo<br/>(from [https://store.steampowered.com/app/2870280/Pogo_Rogue/ Pogo Rogue])",
      "itemfilename1" : imageFor(iconForItem("Pogo Stick", nameOnly=True)),
      "item1"         : "Pogo Stick",
      "itemfilename2" : imageFor(iconForGun("Pogo Gun", nameOnly=True)),
      "item2"         : "Pogo Stick",
      "description"   : "Rogo pogos his way into action! Though a little clumsy on his feet, his unrivaled mobility on his trusty pogo stick opens up new possibilites for navigating the dangers of the Gungeon.",
    },
    "beatrix" : {
      "filename"      : imageFor("beatrix_happy.png"),
      "charname"      : "Beatrix<br/>(from [https://store.steampowered.com/app/433340/Slime_Rancher/ Slime Rancher])",
      "itemfilename1" : imageFor(iconForGun("Vacpack", nameOnly=True)),
      "item1"         : "Vacpack",
      "itemfilename2" : imageFor(iconForGun("Portable Hydro Turret", nameOnly=True)),
      "item2"         : "Portable Hydro Turret",
      "description"   : "Beatrix ventures into a new realm! Her firearm proficieny is very limited, but her ranching expertise lets her wrangle slimes to keep her safe as she explores the Gungeon's depths.",
    },
  }

PASSIVE_TEMPLATE='''
|-
|<div style="min-height: 56px; transform-origin: top; transform: scale(2);">{filename}</div>{itemname}
|{{{{Quality|{quality}}}}}
|{description}
'''

ACTIVE_TEMPLATE='''
|-
|<div style="min-height: 56px; transform-origin: top; transform: scale(2);">{filename}</div>{itemname}
|{{{{Quality|{quality}}}}}
|{cooldown}
|{numuses}
|{description}
'''

GUN_TEMPLATE='''
|-
|<div style="min-height: 56px; transform-origin: top; transform: scale(2);">{filename}</div>{itemname}<br/><small>''"{shortdesc}"''</small>
|{{{{Quality|{quality}}}}}
|{type}
|{magazine}
|{ammo}
|{damage}
|{firerate}
|{reloadspeed}
|{speed}
|{range}
|{knockback}
|{spread}
|{class}
|{description}{mastery}
'''

SYNERGY_TEMPLATE='''
|-
|{synergyname}
|<div style="min-height: 56px; transform-origin: top; transform: scale(2);">{filename1}</div>{item1}
|<div style="min-height: 56px; transform-origin: top; transform: scale(2);">{filename2}</div>{item2}
|{description}
'''

SYNERGY_OPT_TEMPLATE='''
|-
|{synergyname}
|<div style="min-height: 56px; transform-origin: top; transform: scale(2);">{filename1}</div>{item1}
|<div>One of the following:</div><span style="display: flex;"><span style="margin: auto;"><div style="min-height: 56px; transform-origin: top; transform: scale(2);">{filename2}</div>{item2}</span><span style="margin: auto;"><div style="min-height: 56px; transform-origin: top; transform: scale(2);">{filename3}</div>{item3}</span></span>
|{description}
'''

MASTERY_TEMPLATE='''<br/>[[File:Mastery.png]] <b><span style="color:#ee6099">Mastery</span></b>: '''

NPC_TEMPLATE='''
|- style="vertical-align:middle; height: 128px;"
|<div style="transform-origin: center; transform: scale(2);">{filename}</div>
|{npcname}
|<div style="transform-origin: center; transform: scale(2);">{icon}</div>
|{type}
|{description}
'''

ENEMY_TEMPLATE='''
|- style="vertical-align:middle; height: 128px;"
|<div style="transform-origin: center; transform: scale(2);">{filename}</div>
|{enemyname}
|{type}
|{notes}
'''

CHARACTER_TEMPLATE='''
|- style="vertical-align:middle; height: 128px;"
|<div style="transform-origin: center; transform: scale(2);">{filename}</div>
|{charname}
|<div style="min-height: 56px; transform-origin: top; transform: scale(2);">{itemfilename1}</div>{item1}
|<div style="min-height: 56px; transform-origin: top; transform: scale(2);">{itemfilename2}</div>{item2}
|{description}
'''

GAUNTLET_PATH_TEMPLATE='''
|- style="vertical-align:middle; height: 80px;"
|<div style="min-height: 56px; transform-origin: top; transform: scale(2);">{filename}</div>{gunname}<br/>
|{description}
'''

WIKI_TEMPLATE='''
[[Category:Modding]]
{{{{DISPLAYTITLE:GungeonCraft}}}}{{{{Modding}}}}<!--Non-official notice-->

{summary}

== Guns ==

{{| class="sortable wikitable compact-headers" style="text-align:center"
|-
! <div class="rotated-text">Name</div>
! <div class="rotated-text">Quality</div>
! <div class="rotated-text">Type</div>
! data-sort-type="number" |<div class="rotated-text"> Magazine Size</div>
! data-sort-type="number" |<div class="rotated-text">Ammo Capacity</div>
! <div class="rotated-text">Damage</div>
! <div class="rotated-text">{{{{Hover|Fire Rate|Delay between shots; lower number means higher fire rate}}}}</div>
! <div class="rotated-text">{{{{Hover|Reload Time|Number of seconds it takes to reload}}}}</div>
! <div class="rotated-text">Shot Speed</div>
! <div class="rotated-text">Range</div>
! <div class="rotated-text">{{{{Hover|Force|Knockback}}}}</div>
! <div class="rotated-text">{{{{Hover|Spread|Higher number means less accuracy}}}}</div>
! <div class="rotated-text">Class</div>
! <div class="rotated-text">Description</div>
|- class="sort-arrows"
! &nbsp; <!-- Name -->
! &nbsp; <!-- Quality -->
! &nbsp; <!-- Type -->
! &nbsp; <!--  data-sort-type="number" |Magazine Size -->
! &nbsp; <!--  data-sort-type="number" |Ammo Capacity -->
! &nbsp; <!-- Damage -->
! &nbsp; <!-- {{{{Hover|Fire Rate|Delay between shots; lower number means higher fire rate}}}} -->
! &nbsp; <!-- {{{{Hover|Reload Time|Number of seconds it takes to reload}}}} -->
! &nbsp; <!-- Shot Speed -->
! &nbsp; <!-- Range -->
! &nbsp; <!-- Force -->
! &nbsp; <!-- {{{{Hover|Spread|Higher number means less accuracy}}}} -->
! &nbsp; <!-- Class -->
! &nbsp; <!-- Description -->
{guns}
|}}

== Active Items ==

{{| {tablestyle}
!style="width: {iconwidth}"|Name
!style="width: 48px;"|Quality
!Cooldown
!Uses
!style="width: 50%"|Effect
{actives}
|}}

== Passive Items ==

{{| {tablestyle}
!style="width: {iconwidth}"|Name
!style="width: 48px;"|Quality
!Effect
{passives}
|}}

== Synergies ==

{{| {tablestyle}
!style="width: {iconwidth}"|Name
!colspan="2"|Items
!Effect
{synergies}
|}}

== NPCs ==

{{| {tablestyle}
!style="font-weight: bold; width: 160px;"|Icon
!Name
!Room Icon
!Type
!style="width: 50%"|Description
{npcs}
|}}

== Enemies ==

{{| {tablestyle}
!style="font-weight: bold; width: 112px;"|Icon
!Name
!Type
!style="width: 50%"|Notes
{enemies}
|}}

== Custom Characters ==

{{| {tablestyle}
!style="font-weight: bold; width: 112px;"|Icon
!Name
!Starting Item
!Starting Gun
!style="width: 50%"|Description
{characters}
|}}

== The Gauntlet ==

{gauntletsummary}

{{| {tablestyle}
!style="font-weight: bold; width: 112px;"|Path Name
!Path Gimmick
{gauntletpaths}
|}}
'''

if __name__ == "__main__":
  main()
