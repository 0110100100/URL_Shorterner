using System.ComponentModel.DataAnnotations;

public class UrlMapping
{
    public int Id { get; set; }

    public required string LongUrl { get; set; }
    public required string ShortCode { get; set; }

    public DateTime CreatedAt { get; set; }

    public int ClickCount { get; set; }
}