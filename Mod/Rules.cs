namespace Suantou.ArenaQuestConverter;

// Audited SPT 5.0.0 condition identities. No game data files are embedded.
internal static partial class Converter
{
    private enum Goal { Pmc, Survive, Fail }
    private sealed record Objective(string Id, string CounterId, string Shape, int Count, Goal Mode, bool Failure, bool Consecutive);
    private sealed record Plan(string Id, int FinishCount, int FailCount, Objective[] Objectives);
    private static readonly Plan[] Plans =
    [
        // Professional Fitness - Part 1
        new Plan("69788d4e963f08d9140bce19", 1, 0, [
            new Objective("69788d4e963f08d9140bce1c", "69788d4e963f08d9140bce1d", "ArenaGameMode:69788c7c03d90109c450897c", 1, Goal.Survive, false, false)
        ]),
        // Arena Business
        new Plan("697878057aa1273126030fb0", 3, 0, []),
        // Hold the Lead
        new Plan("69789660b2187365e70bb94a", 1, 0, [
            new Objective("69789660b2187365e70bb94d", "69789660b2187365e70bb94e", "Kills:697895f435f7ab67bca3004b", 75, Goal.Pmc, false, false)
        ]),
        // Professional Fitness - Part 2
        new Plan("6978907718bd6d7cbd0e8b8e", 1, 0, [
            new Objective("6978907718bd6d7cbd0e8b91", "6978907718bd6d7cbd0e8b92", "Kills:69788fd2dac67434f88deffd", 20, Goal.Pmc, false, false)
        ]),
        // To Great Heights! - Part 3
        new Plan("6834202a186efa3c5b07f9a2", 1, 0, [
            new Objective("6834202a186efa3c5b07f9a5", "6834202a186efa3c5b07f9a6", "ArenaPlayerInTeamPlace:662bb201589b7f21d7ab98fa|ArenaMatchPlace:67ebc19b79b4cd1899cb20f7|ArenaGameMode:67ebc1c58d7ea222b89fc914", 2, Goal.Survive, false, false)
        ]),
        // To Great Heights! - Part 1
        new Plan("68341eb25619c8e2a9031501", 1, 0, [
            new Objective("68341eb25619c8e2a9031504", "68341eb25619c8e2a9031505", "ArenaGameMode:67e6b4973c1bd8c7580d35e0|ArenaMatchPlace:67ee87fa75a5d18861fe8f88", 1, Goal.Survive, false, false)
        ]),
        // To Great Heights! - Part 2
        new Plan("68341f6fe2e7ef70a3060a0a", 1, 0, [
            new Objective("68341f6fe2e7ef70a3060a0d", "68341f6fe2e7ef70a3060a0e", "ArenaMatchPlace:662bb1d4ca68a2b005fec235|ArenaGameMode:67ebc00f64bf2bb2c06cb316", 1, Goal.Survive, false, false)
        ]),
        // To Great Heights! - Part 4
        new Plan("683421515619c8e2a9031511", 3, 1, [
            new Objective("683421515619c8e2a9031515", "683421515619c8e2a9031517", "ArenaMatchPlace:662bb2388b3c444461ffb064|ArenaGameMode:67e6b98f03a97a9405ed4a6f", 3, Goal.Survive, false, false),
            new Objective("683421515619c8e2a9031518", "683421515619c8e2a903151a", "ArenaMatchPlace:665493ba8eccaaf27ad398ee|ArenaGameMode:67e6b9ccd421544953a7344d", 4, Goal.Fail, false, false),
            new Objective("683421515619c8e2a903151b", "683421515619c8e2a903151d", "ArenaMatchPlace:662bb253ac4727ee1149a1c7|ArenaGameMode:67e6b9dff89be0b1dbd371e5", 4, Goal.Fail, true, false)
        ]),
        // To Great Heights! - Part 5
        new Plan("68342265a8d674b5740b31f0", 1, 0, [
            new Objective("6978a3305f21afb01d7e0c53", "6978a33058de046ec967b95f", "ArenaMatchPlace:6978a338778a3f6f1850b118|ArenaPlayerInTeamPlace:6978a3596f8e92aa3e53daae|ArenaGameMode:6992ee9b66e7547620cfa977", 1, Goal.Survive, false, false)
        ]),
        // Against the Conscience - Part 2
        new Plan("68342446a8d674b5740b31fc", 1, 0, [
            new Objective("68342446a8d674b5740b31ff", "68342446a8d674b5740b3200", "Kills:663b9bde92a93ce2d8b0b835", 100, Goal.Pmc, false, false)
        ]),
        // To Great Heights! - Part 6
        new Plan("697895277d31587eab080266", 1, 0, [
            new Objective("6978a2bc18130b67d9156d7a", "6978a2bc01697e6ebf643216", "ArenaMatchPlace:6978a2cbad936697b20fd515|ArenaGameMode:6978a2d146885bc505839a09", 2, Goal.Survive, false, true)
        ]),
    ];
}
