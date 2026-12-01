using Volo.Abp.Identity;

namespace Medo;

public static class MedoConsts
{
    public const string DbTablePrefix = "App_";
    public const string? DbSchema = null;
    public const string AdminEmailDefaultValue = IdentityDataSeedContributor.AdminEmailDefaultValue;
    public const string AdminPasswordDefaultValue = "1q2w3E*";
}
