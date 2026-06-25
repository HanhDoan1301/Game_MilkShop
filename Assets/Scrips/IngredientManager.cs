using UnityEngine;

public class IngredientManager : MonoBehaviour
{
    public static IngredientManager Instance;

    public int suaTuoi = 10;
    public int tranChauDen = 5;
    public int tranChauTrang = 5;
    public int nhaDam = 5;

    void Awake()
    {
        Instance = this;
    }

    public bool UseIngredient(string ingredient)
    {
        switch (ingredient)
        {
            case "SuaTuoi":

                if (suaTuoi <= 0)
                    return false;

                suaTuoi--;
                return true;

            case "TranChauDen":

                if (tranChauDen <= 0)
                    return false;

                tranChauDen--;
                return true;

            case "TranChauTrang":

                if (tranChauTrang <= 0)
                    return false;

                tranChauTrang--;
                return true;

            case "NhaDam":

                if (nhaDam <= 0)
                    return false;

                nhaDam--;
                return true;
        }

        return false;
    }
    public int GetAmount(string ingredientName)
    {
        switch (ingredientName)
        {
            case "SuaTuoi":
                return suaTuoi;

            case "TranChauDen":
                return tranChauDen;

            case "TranChauTrang":
                return tranChauTrang;

            case "NhaDam":
                return nhaDam;
        }

        return 0;
    }
}