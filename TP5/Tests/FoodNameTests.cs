// Pruebas de FoodName, el nombre con el que TrayManager compara la comida del plato con el pedido. Está fuera de Assets
// para que Unity no lo compile; el CI lo compila junto con Assets/Scripts/FoodName.cs y lo corre con el Mono del editor.
using System;

static class FoodNameTests
{
    // Los pedidos salen de esta lista (TrayManager.foodNames)
    static readonly string[] Foods = {
        "cherry cupcake", "blue cupcake", "black cupcake", "ddl cupcake", "oreo cupcake",
        "light pink donut", "pink donut", "blue donut", "yellow donut", "chocolateCake",
    };

    static int failures;

    static void Expect(bool ok, string what)
    {
        if (!ok)
        {
            failures++;
            Console.WriteLine("FALLA: " + what);
        }
    }

    static int Main()
    {
        // Nombres de los objetos de las bandejas de Showcase (full).prefab, más el "(Clone)" que agrega el
        // ReticleManager al agarrarlos
        string[] picked = {
            "cherry cupcake (10)", "blue cupcake", "black cupcake", "ddl cupcake", "oreo cupcake",
            "light pink donut (4)", "pink donut (3)", "blue donut", "yellow donut", "chocolateCake (11)",
        };
        for (int i = 0; i < picked.Length; i++)
        {
            string name = FoodName.Of(picked[i] + "(Clone)");
            Expect(name == Foods[i], picked[i] + "(Clone) da \"" + name + "\" y se esperaba \"" + Foods[i] + "\"");
            int matches = 0;
            foreach (string food in Foods)
            {
                if (name == food)
                {
                    matches++;
                }
            }
            Expect(matches == 1, picked[i] + " coincide con " + matches + " comidas del pedido");
        }

        // El error que se corrigió: con Contains, una dona rosa clara contaba como rosa
        Expect(FoodName.Of("light pink donut (2)(Clone)") != "pink donut", "la dona rosa clara cuenta como rosa");
        Expect(FoodName.Of("blue donut") == "blue donut", "un nombre sin sufijos cambia");
        Expect(FoodName.Of("pink donut(Clone)(Clone)") == "pink donut", "no saca dos (Clone)");
        Expect(FoodName.Of("blue donut (12)") == "blue donut", "no saca un número de dos cifras");

        Console.WriteLine(failures == 0 ? "FoodName: todo bien" : failures + " fallas");
        return failures == 0 ? 0 : 1;
    }
}
