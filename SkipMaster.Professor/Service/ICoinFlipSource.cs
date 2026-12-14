using SkipMaster.Professor.Model;

namespace SkipMaster.Professor.Service;

public interface ICoinFlipSource
{
    bool NextBoolean(int seed, int day, Subject subject);
}

public sealed class RandomCoinFlipSource : ICoinFlipSource
{
    public bool NextBoolean(int seed, int day, Subject subject) =>
        new Random(SeedMixer.Mix(seed, day, (int)subject)).Next(2) == 1;
}
