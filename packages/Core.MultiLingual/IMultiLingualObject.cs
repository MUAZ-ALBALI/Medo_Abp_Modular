namespace Core.MultiLingual;

public interface IMultiLingualObject<TTranslation> where TTranslation : class, IObjectTranslation
{
    List<TTranslation> Translations { get; set; }

    string GetTranslatedProp(string name, string lang = null);
}
