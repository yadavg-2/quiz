namespace App.Core.Models;

public class AppSettings
{
    public int Id { get; set; }
    public string? Theme { get; set; }
    public string DatabasePath { get; set; } = "mcq_app.db";
}
