using Yitter.IdGenerator;

namespace IdentityFold.Infrastructure.Persistence;

public static class SnowflakeIdGenerator
{
    public static void Initialize(ushort workerId = 1)
    {
        YitIdHelper.SetIdGenerator(new IdGeneratorOptions(workerId));
    }

    public static long NextId() => YitIdHelper.NextId();
}
