namespace GenshinOptimizer.Models
{
    public class Postava
    {
        public int Id           { get; set; }
        public string Jmeno     { get; set; } = "";
        public string Element   { get; set; } = "";
        public string Role      { get; set; } = "";
        public string ZbranTyp  { get; set; } = "";
        public string Region    { get; set; } = "";
        public string? Archon   { get; set; }

        // Loaded separately
        public Zbran?         Zbran      { get; set; }
        public ArtefaktovySet? ArtSet    { get; set; }
        public List<Schopnost> Schopnosti { get; set; } = new();
        public VybaveniPostavy? Vybaveni  { get; set; }
    }

    public class Region
    {
        public int    Id     { get; set; }
        public string Nazev  { get; set; } = "";
        public string? Archon { get; set; }
    }

    public class Element
    {
        public int    Id    { get; set; }
        public string Nazev { get; set; } = "";
    }

    public class Zbran
    {
        public int    Id        { get; set; }
        public string Nazev     { get; set; } = "";
        public string Typ       { get; set; } = "";
        public int    Vzacnost  { get; set; }
        public int    LvlZbrane { get; set; } = 1;

        public string Stars => new string('★', Vzacnost);
        public string StarColor => Vzacnost == 5 ? "#C8A96E" : Vzacnost == 4 ? "#A78BCA" : "#6CA0D6";
    }

    public class ArtefaktovySet
    {
        public int    Id       { get; set; }
        public string Nazev    { get; set; } = "";
        public string? Bonus2ks { get; set; }
        public string? Bonus4ks { get; set; }
    }

    public class Artefakt
    {
        public int    Id           { get; set; }
        public string Nazev        { get; set; } = "";
        public string TypSlotu     { get; set; } = "";
        public int    LvlArtefaktu { get; set; }
        public int?   SetId        { get; set; }
        public string? SetNazev    { get; set; }
    }

    public class Schopnost
    {
        public int    Id        { get; set; }
        public int    PostavaId { get; set; }
        public string Nazev     { get; set; } = "";
        public string Typ       { get; set; } = "";
        public string? Popis    { get; set; }
    }

    public class VybaveniPostavy
    {
        public int   PostavaId   { get; set; }
        public int?  ZbranId     { get; set; }
        public int?  Artefakt1Id { get; set; }
        public int?  Artefakt2Id { get; set; }
        public int?  Artefakt3Id { get; set; }
        public int?  Artefakt4Id { get; set; }
        public int?  Artefakt5Id { get; set; }
    }

    // ── Optimizer result ────────────────────────────────────────
    public class OptimalizaceVysledek
    {
        public Zbran?          DoporucenaZbran  { get; set; }
        public ArtefaktovySet? DoporucenySety   { get; set; }
        public double          OdhadovaneDmg    { get; set; }
        public double          VysledneER       { get; set; }
        public double          VysledneCritRate { get; set; }
        public double          VysledneCritDmg  { get; set; }
        public string          Vysvetleni       { get; set; } = "";
        public List<SetPorovnani> Porovnani     { get; set; } = new();
    }

    public class SetPorovnani
    {
        public string SetNazev   { get; set; } = "";
        public double DmgBonus   { get; set; }
        public bool   JeDoporuceny { get; set; }
    }
}
