namespace Netflix.Catalog.Functions.Models
{
    public class CatalogItem
    {
        public int Id { get; set; }
        public string? Titulo { get; set; }
        public string? Genero { get; set; }
        public int? Ano { get; set; }
        public int? Classificacao { get; set; }
        public bool Disponivel { get; set; }
        public string? UrlCapa { get; set; }
    }
}
