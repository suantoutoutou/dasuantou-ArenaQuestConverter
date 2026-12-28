using System.Text.Json.Nodes;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Utils;
using SPTarkov.Server.Core.Utils.Json;
using Suantou.ArenaQuestConverter;

// Guard against accidentally requiring only the original patch release.
var releaseMetadata = new Suantou.ArenaQuestConverter.Metadata();
foreach (var target in new[] { "5.0.0", "5.0.1" })
    if (!releaseMetadata.SptVersion.IsSatisfied(new SemanticVersioning.Version(target), true))
        throw new InvalidDataException($"Expected SPT {target} to be supported");
foreach (var target in new[] { "4.1.7", "5.1.0" })
    if (releaseMetadata.SptVersion.IsSatisfied(new SemanticVersioning.Version(target), true))
        throw new InvalidDataException($"Unexpected SPT {target} compatibility");


static void Check(bool value, string message)
{
    if (!value) throw new InvalidDataException(message);
}

if (args.Length != 1) throw new ArgumentException("Pass the path to SPT_Data/database/templates/quests.json.");
var json = new JsonUtil([new SptJsonConverterRegistrator()]);
var db = json.DeserializeFromFile<Dictionary<string,Quest>>(args[0])!;
var before = db.ToDictionary(kv => kv.Key, kv => json.Serialize(kv.Value, false)!);
var arena = db.Where(kv => kv.Value.ProgressSource == "arena").Select(kv => kv.Key).ToArray();
Check(arena.Length == 11, "Expected the 11 stock Arena quests.");
Check(!typeof(Metadata).Assembly.GetReferencedAssemblies().Any(a => a.Name!.Contains("Fika") || a.Name.Contains("SpecialServer")), "Unexpected dependency");
Check(Converter.Apply(db.Values) == (11,12), "Count mismatch");
int pmc=0, failure=0, consecutive=0, survive=0;
var kills=new List<double>();
var extracts=new List<double>();
foreach(var (id,q) in db)
{
    var after = json.Serialize(q,false)!;
    if (!arena.Contains(id))
    {
        Check(before[id]==after, "Unrelated quest changed: "+id);
        continue;
    }
    Check(q.ProgressSource=="eft" && q.AcceptanceAndFinishingSource=="eft"
        && q.ArenaLocations?.Count==0 && q.GameModes?.Count==0, "Quest tags "+id);
    var original = JsonNode.Parse(before[id])!.AsObject();
    var edited = JsonNode.Parse(after)!.AsObject();
    // Remove exactly the fields that are allowed to change. Compare every remaining field.
    foreach(var obj in new[]{original,edited})
    {
        foreach(var key in new[]{"progressSource","acceptanceAndFinishingSource","arenaLocations","gameModes"}) obj.Remove(key);
        foreach(var lang in new[]{"ch","en"})obj["localization"]![lang]!.AsObject().Remove(q.Description);
        foreach(var phase in new[]{"AvailableForFinish","Fail"})
        foreach(var cond in obj["conditions"]![phase]!.AsArray())
        {
            if (cond!["counter"] is not JsonObject counter) continue;
            counter.Remove("conditions");
            foreach(var lang in new[]{"ch","en"})obj["localization"]![lang]!.AsObject().Remove(cond["id"]!.ToString());
        }
    }
    Check(JsonNode.DeepEquals(original,edited),"Unexpected field/reward/prerequisite change: "+id);
    var parsed=json.Deserialize<Quest>(after)!;
    foreach(var c in parsed.Conditions.AvailableForFinish.Concat(parsed.Conditions.Fail))
    {
        if(c.Counter==null)continue;
        var item=c.Counter.Conditions.Single();
        var ch=parsed.Localization!["ch"][c.Id.ToString()];
        var en=parsed.Localization!["en"][c.Id.ToString()];
        Check(ch.Contains(c.Value!.Value.ToString()) && en.Length>8,"Missing objective "+c.Id);
        if (item.ConditionType=="Kills")
        {
            Check(item.Target?.Item=="AnyPmc" && ch.Contains("PMC") && en.Contains("PMC"),"Kill target");
            pmc++; kills.Add(c.Value.Value);
        }
        else if (item.ConditionType=="ExitStatus" && item.Status is ["Survived"])
        {
            if (c.IsResetOnConditionFailed==true)
            {
                Check(c.Value==2 && ch.Contains("连续") && en.Contains("consecutive"),"Streak");
                consecutive++;
            }
            survive++; extracts.Add(c.Value.Value);
        }
        else
        {
            Check(item.ConditionType=="ExitStatus" && item.Status is ["Killed","MissingInAction"]
                && c.Value==4 && ch.Contains("失败") && en.Contains("Failure") && en.Contains('4'),"Failure");
            failure++;
        }
    }
}
Check((pmc,survive,consecutive,failure)==(3,7,1,2),"Unexpected counter mix");
Check(kills.Order().SequenceEqual(new double[]{20,75,100}),"Kill totals");
Check(extracts.Order().SequenceEqual(new double[]{1,1,1,1,2,2,3}),"Extraction totals");
Console.WriteLine($"PASS: {db.Count} quests, 11 converted, {db.Count-11} untouched; 12 objectives. Bilingual text, failure pair, PMC filters, streak, handover and unchanged fields verified.");
string Current(IEnumerable<Quest> qs)=>json.Serialize(qs.ToArray(),false)!;
var selected = arena.Select(id=>db[id]).ToArray();
string once=Current(selected);
Check(Converter.Apply(selected)==(0,0) && once==Current(selected),"Duplicate conversion");
Console.WriteLine("PASS: repeat invocation changes nothing.");

void Reject(string label, Action<Dictionary<string,Quest>> change)
{
    var input=arena.ToDictionary(id=>id,id=>json.Deserialize<Quest>(before[id])!);
    change(input);
    string snapshot=Current(input.Values);
    try { Converter.Apply(input.Values); }
    catch (InvalidDataException)
    {
        Check(snapshot==Current(input.Values),"Partial change: "+label);
        Console.WriteLine("PASS: blocked without partial edits: "+label); return;
    }
    throw new Exception("Unexpectedly converted: "+label);
}
const string last="697895277d31587eab080266";
const string fourth="683421515619c8e2a9031511";
Reject("missing quest", x=>x.Remove(last));
Reject("partial conversion", x=>x[last].ProgressSource="eft");
Reject("missing language", x=>x[last].Localization!.Remove("ch"));
Reject("counter threshold", x=>x[fourth].Conditions.Fail.Single().Value=5);
Reject("payment changed", x=>x[fourth].Conditions.AvailableForFinish.First().Value=1);
Reject("missing subcondition", x=>x[last].Conditions.AvailableForFinish.Single().Counter!.Conditions.Clear());
Reject("streak lost", x=>x[last].Conditions.AvailableForFinish.Single().IsResetOnConditionFailed=false);
Reject("Arena Business dependency", x=>x["697878057aa1273126030fb0"].Conditions.AvailableForFinish[0].Status!.Clear());
Console.WriteLine("All offline checks passed.");
