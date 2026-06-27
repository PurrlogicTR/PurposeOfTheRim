namespace PurposeOfTheRim
{
    // Canaux de personnalite lisibles chez Trauma (par reflexion) ou approximes depuis
    // les traits vanilla. Valeur normalisee -1..+1 (0 = neutre). On ne reference JAMAIS
    // les enums de Trauma : on mappe par nom de champ au moment de lire (zero dependance).
    public enum PersonalityChannel
    {
        Empathy,      // Brutal (-)      <-> Compatissant (+)
        Temperament,  // Placide (-)     <-> Volcanique (+)
        Resilience,   // Fragile (-)     <-> Endurci (+)
        Sociability,  // Solitaire (-)   <-> Gregaire (+)
        Optimism,     // Sombre (-)      <-> Lumineux (+)
        Ambition,     // Nonchalant (-)  <-> Ambitieux (+)
        Honesty,      // Manipulateur (-) <-> Honnete (+)
    }

    // Affinite d'un drive pour un pole de personnalite. weight signe : >0 favorise le
    // pole haut, <0 le pole bas. Pondere le tirage du drive a la generation pour que la
    // personnalite et la vocation soient coherentes (pas de tueur ultra-empathique).
    public class PersonalityAffinity
    {
        public PersonalityChannel channel;
        public float weight = 1f;
    }
}
