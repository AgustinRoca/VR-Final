using System.Text.RegularExpressions;

// El nombre de comida de un objeto, sin los sufijos que agrega Unity: "light pink donut (2)(Clone)" es
// "light pink donut". Los pedidos comparan este nombre entero, porque "light pink donut" contiene "pink donut".
public static class FoodName
{
    static readonly Regex Suffixes = new Regex(@"(\s*\((Clone|\d+)\))+$");

    public static string Of(string objectName)
    {
        return Suffixes.Replace(objectName, "");
    }
}
